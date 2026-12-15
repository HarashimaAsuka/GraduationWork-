using System.Collections.Generic;
using UnityEngine;

namespace ShoryoumaTaxi
{
    /// <summary>
    /// v43 で増えた「手応え」と「差し替え」のまとめ。
    ///   ・ヒットストップ／揺れの強さ3段階（s/m/l）／ヒットマーク／照準（1つだけ、くっきり）
    ///   ・モデルの差し替え：TaxiModelSet にプレハブを入れると仮モデルの代わりに使う（空なら仮モデル）
    ///   ・調整用の数値：TaxiTuning（空なら初期値）
    /// </summary>
    public partial class IllegalTaxi
    {
        // ---- 調整用の数値（インスペクターで tuning が空なら初期値を使う） ----
        TaxiTuning tuningFallback;
        TaxiTuning T
        {
            get
            {
                if (tuning != null) return tuning;
                if (tuningFallback == null) tuningFallback = ScriptableObject.CreateInstance<TaxiTuning>();
                return tuningFallback;
            }
        }

        // ---- ヒットストップと揺れ ----
        // kind：'s' 小（塩が当たった）／'m' 中（被弾・撃破）／'l' 大（体当たり・決戦の段替わり）
        void Juice(float stop, char kind)
        {
            float k = T.hitstopMul;
            hitstop = Mathf.Max(hitstop, stop * k);
            float amp = kind == 's' ? 0.18f : kind == 'm' ? 0.42f : 0.8f, dur = kind == 's' ? 0.18f : kind == 'm' ? 0.3f : 0.55f;
            if (shake > 0 && shakeAmp > amp * T.shakeMul) return;   // 強い揺れの最中は弱い揺れで上書きしない
            shakeKind = kind; shakeAmp = amp * T.shakeMul; shakeDur = shake = dur;
        }
        // 最初に強く、だんだん収まる
        float ShakeNow() => shake > 0 ? shakeAmp * Mathf.Pow(Mathf.Clamp01(shake / Mathf.Max(0.01f, shakeDur)), 1.5f) : 0;

        // ---- 照準とヒットマーク ----
        GameObject aimMark; Material aimMat;
        class HitM { public GameObject star, ring; public Material sm, rm; public float t = 9, size, spin; public Vector3 w; }
        readonly List<HitM> hitMarks = new List<HitM>();
        const float AIM_DIST = 28f;   // 照準を置く距離（塩が飛んでいく先）

        void BuildJuice()
        {
            // 照準：四隅のカギと中心の点。ミップマップなしでくっきり。画面上の大きさは一定
            var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[256 * 256];
            for (int j = 0; j < 256; j++) for (int i = 0; i < 256; i++)
            {
                float x = Mathf.Abs(i - 127.5f), yy = Mathf.Abs(j - 127.5f), a = 0;
                bool corner = (x > 78 && x < 118 && yy > 108 && yy < 118) || (yy > 78 && yy < 118 && x > 108 && x < 118);
                if (corner) a = 1;
                if (x * x + yy * yy < 7 * 7) a = 1;
                px[j * 256 + i] = new Color(1, 1, 1, a);
            }
            tex.SetPixels(px); tex.Apply(false, true);
            aimMat = ModelFactory.OverlayMat(Color.white, 3100); aimMat.mainTexture = tex;
            aimMark = ModelFactory.Prim(PrimitiveType.Quad, fx, Vector3.zero, Vector3.one, aimMat); aimMark.name = "aimMark"; aimMark.SetActive(false);

            // ヒットマーク（Web版 v43 と同じ）：黒い縁の8方向の星（白→黄→橙）と、広がる白い輪。明るい背景でも暗い背景でも見える
            var star = StarTex(); var ring = RingTex();
            for (int i = 0; i < 12; i++)
            {
                var h = new HitM { sm = new Material(SpriteShader()) { mainTexture = star, renderQueue = 3091 }, rm = new Material(SpriteShader()) { mainTexture = ring, renderQueue = 3090 } };
                h.star = ModelFactory.Prim(PrimitiveType.Quad, fx, Vector3.zero, Vector3.one, h.sm); h.star.name = "hitStar"; h.star.SetActive(false);
                h.ring = ModelFactory.Prim(PrimitiveType.Quad, fx, Vector3.zero, Vector3.one, h.rm); h.ring.name = "hitRing"; h.ring.SetActive(false);
                hitMarks.Add(h);
            }
        }
        // 色つきの絵をそのまま出す（奥行きを無視して一番手前に描く）シェーダー
        static Shader spriteSh;
        static Shader SpriteShader()
        {
            if (spriteSh == null) spriteSh = Shader.Find("Sprites/Default");
            if (spriteSh == null) spriteSh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            return spriteSh;
        }
        static Texture2D StarTex()
        {
            const int n = 128; var tx = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pts = new Vector2[16];
            for (int i = 0; i < 16; i++) { float r = i % 2 == 1 ? 0.16f : (i % 4 != 0 ? 0.34f : 0.46f), a = i / 16f * Mathf.PI * 2; pts[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r); }
            var px = new Color[n * n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                var p = new Vector2((i + 0.5f) / n - 0.5f, (j + 0.5f) / n - 0.5f);
                bool inside = false; float dEdge = 9;
                for (int k = 0, l = 15; k < 16; l = k++)
                {
                    var a = pts[k]; var b = pts[l];
                    if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
                    var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); dEdge = Mathf.Min(dEdge, (a + ab * t - p).magnitude);
                }
                Color c = new Color(0, 0, 0, 0);
                if (inside)
                {
                    float rr = p.magnitude / 0.46f;
                    c = rr < 0.45f ? Color.Lerp(Color.white, new Color(1, 0.95f, 0.63f), rr / 0.45f) : Color.Lerp(new Color(1, 0.95f, 0.63f), new Color(1, 0.6f, 0.23f), (rr - 0.45f) / 0.55f);
                    c.a = 1;
                }
                if (dEdge < 0.035f) c = new Color(0.08f, 0.04f, 0.08f, 0.95f);   // 黒い縁
                px[j * n + i] = c;
            }
            tx.SetPixels(px); tx.Apply(false, true); return tx;
        }
        static Texture2D RingTex()
        {
            const int n = 128; var tx = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                float d = Mathf.Abs(new Vector2((i + 0.5f) / n - 0.5f, (j + 0.5f) / n - 0.5f).magnitude - 0.4f);
                px[j * n + i] = d < 0.025f ? Color.white : d < 0.045f ? new Color(0.08f, 0.04f, 0.08f, 0.8f) : new Color(0, 0, 0, 0);
            }
            tx.SetPixels(px); tx.Apply(false, true); return tx;
        }
        int hitIdx;
        void HitMark(Vector3 w, float size, Color c)
        {
            if (hitMarks.Count == 0) return;
            var h = hitMarks[hitIdx = (hitIdx + 1) % hitMarks.Count];
            h.t = 0; h.size = size; h.w = w; h.spin = R(0, 360); h.sm.color = c; h.rm.color = c;
        }
        void HitMarkAt(float x, float yy, float z, float size, int hex = 0xffffff) => HitMark(Road.WP(x, yy, z), size, ModelFactory.Hex(hex));
        void UpdateJuiceView(float rdt, bool aiming, bool locked)
        {
            // 照準：塩の通り道（カメラの正面）に1つだけ。敵が線上にいると赤
            SetVis(aimMark, aiming);
            if (aiming)
            {
                AimLine(out var w0, out var ddx, out var ddz);
                var p = w0 + new Vector3(ddx * AIM_DIST, AIM_DIST, ddz * AIM_DIST);
                float dist = Vector3.Distance(cam.transform.position, p);
                float size = dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2 * 0.055f;   // β版：画面の高さの 5.5%（少し小さく）
                aimMark.transform.SetPositionAndRotation(p, Quaternion.LookRotation(cam.transform.forward, cam.transform.up));
                aimMark.transform.localScale = Vector3.one * size;
                aimMat.color = locked ? ModelFactory.Hex(0xff4060) : new Color(1, 1, 1, 0.92f);
            }
            // ヒットマーク：星は少しふくらみながら回って消え、輪は大きく広がって消える（0.28秒。ヒットストップ中も動く）
            var face = Quaternion.LookRotation(cam.transform.forward, cam.transform.up);
            foreach (var h in hitMarks)
            {
                bool on = h.t <= 0.28f; SetVis(h.star, on); SetVis(h.ring, on); if (!on) continue;
                h.t += rdt; float k = Mathf.Clamp01(h.t / 0.28f);
                var hp = h.w - cam.transform.forward * 2.5f;   // 当たった物より少し手前に出す（物に隠れないように）
                h.star.transform.SetPositionAndRotation(hp, face * Quaternion.Euler(0, 0, h.spin + k * 34));
                h.star.transform.localScale = Vector3.one * h.size * (1.6f + 0.6f * k);
                h.ring.transform.SetPositionAndRotation(hp, face);
                h.ring.transform.localScale = Vector3.one * h.size * (1 + 3.2f * k);
                var sc = h.sm.color; sc.a = 1 - k * k; h.sm.color = sc;
                var rc = h.rm.color; rc.a = (1 - k) * 0.9f; h.rm.color = rc;
            }
            // 塩が当たった敵は一瞬白く光る
            foreach (var c in cops)
            {
                if (c.glow == null) continue;
                SetVis(c.glow, c.flash > 0 && c.go.activeSelf);
            }
            // 決戦の体力：赤いバーの後ろを白い残りがゆっくり追う
            if (trailWait > 0) trailWait -= rdt; else hpTrail = Mathf.MoveTowards(hpTrail, bossHp, rdt * bossHpMax * 0.6f);
            if (hpTrail < bossHp) hpTrail = bossHp;
        }

        // ============================================================
        //  β版（12/8）の指摘で足したもの
        // ============================================================
        // 照準の下に重なって見える敵を探す（カメラから照準を通る線に、いちばん近い手前の敵）
        bool AimTarget(out Vector3 q)
        {
            q = Vector3.zero;
            if (cam == null) return false;
            AimLine(out var w0, out var ddx, out var ddz);
            var aimP = w0 + new Vector3(ddx * AIM_DIST, AIM_DIST, ddz * AIM_DIST);
            var camP = cam.transform.position; var u = (aimP - camP).normalized;
            float best = 1e9f; bool found = false; Vector3 bestQ = Vector3.zero;
            void Try(float ty, float tx, float tz, float r)
            {
                if (ty - y < 3 || ty - y > 90) return;
                var tq = Road.WP(tx, ty, tz); var v = tq - camP; float along = Vector3.Dot(v, u);
                if (along <= 0) return;
                float off = (v - u * along).magnitude;
                if (off < r + 0.5f + along * 0.015f && along < best) { best = along; bestQ = tq; found = true; }
            }
            foreach (var c in cops) if (!c.dead && c.mode != "enter") Try(c.y, c.x, c.z, c.r);
            if (bossM != null && bossM.root.activeSelf && phase == "back") Try(bossY, bossX, bossZ, 3.6f);
            if (B != null)
            {
                foreach (var h in B.hands) if (!h.dead) Try(h.y, h.x, h.z, 1.8f);
                foreach (var gd in B.guards) if (!gd.dead) Try(gd.y, gd.x, gd.z, 1.4f);
            }
            q = bestQ; return found;
        }
        // 自機の塩：青
        static Material saltBlue;
        static Material SaltBlueMat() { if (saltBlue == null) saltBlue = Mats.Unlit(ModelFactory.Hex(0x58c0ff)); return saltBlue; }
        // 敵の弾：元の2Dの弾（黒い縁・赤・白い芯）を3Dの玉にしたもの。赤黒い
        static Material pelletMat, pelletRimMat, pelletCoreMat;
        GameObject Pellet3D()
        {
            if (pelletMat == null) { pelletMat = ModelFactory.StdE(0xd01828, 0x700810, 1f, 0.6f); pelletRimMat = Mats.Unlit(ModelFactory.Hex(0x120406)); pelletCoreMat = Mats.Unlit(ModelFactory.Hex(0xffd0d0)); }
            var g = new GameObject("弾");
            ModelFactory.Prim(PrimitiveType.Sphere, g.transform, new Vector3(0, 0, -0.18f), Vector3.one * 1.2f, pelletRimMat);   // 黒い縁（後ろに少し大きく）
            ModelFactory.Prim(PrimitiveType.Sphere, g.transform, Vector3.zero, Vector3.one * 1.0f, pelletMat);
            ModelFactory.Prim(PrimitiveType.Sphere, g.transform, new Vector3(0, 0, 0.36f), Vector3.one * 0.44f, pelletCoreMat);
            foreach (var c in g.GetComponentsInChildren<Collider>()) Destroy(c);
            ModelFactory.GlowQ(g.transform, 0xff3040, 2.6f, 0.6f, new Vector3(0, 0, -0.4f));
            return g;
        }
        // 魂の後光：珍しいほど大きく、強く光る（＝高い）
        static Material rayMat;
        static readonly float[] HALO_SIZE = { 3.0f, 4.6f, 6.4f };
        static readonly float[] HALO_ALPHA = { 0.45f, 0.75f, 1f };
        void SoulHalo(GameObject g, int rare)
        {
            int i = Mathf.Clamp(rare, 0, 2);
            var halo = g.transform.Find("halo");
            if (halo != null) { halo.localScale = Vector3.one * HALO_SIZE[i]; Tint(halo.gameObject, new Color(1f, 0.86f, 0.45f, HALO_ALPHA[i])); }
            // 後光の板（光背のように、平たい板を円に並べる。長さはばらばら。珍しいほど多く長い）
            if (rayMat == null) rayMat = Mats.Unlit(ModelFactory.Hex(0xffd060));
            var rays = new GameObject("後光").transform; rays.SetParent(g.transform, false); rays.localPosition = new Vector3(0, 0, -0.25f);
            int n = new[] { 12, 16, 24 }[i]; float bl = new[] { 0.55f, 0.85f, 1.25f }[i], w = new[] { 0.09f, 0.11f, 0.13f }[i], r0 = 0.72f;
            for (int k = 0; k < n; k++)
            {
                float ang = k / (float)n * Mathf.PI * 2, len = bl * (k % 2 == 1 ? 0.55f : 1f) * (0.8f + 0.4f * Mathf.Abs(Mathf.Sin(k * 2.3f + i)));
                var q = ModelFactory.Prim(PrimitiveType.Quad, rays, new Vector3(Mathf.Cos(ang) * (r0 + len / 2), Mathf.Sin(ang) * (r0 + len / 2), 0), new Vector3(w, len, 1), rayMat, new Vector3(0, 0, ang * Mathf.Rad2Deg - 90f));
                foreach (var c in q.GetComponents<Collider>()) Destroy(c);
                // 裏からも見えるように、裏向きの板も置く
                var qb = ModelFactory.Prim(PrimitiveType.Quad, rays, q.transform.localPosition, new Vector3(w, len, 1), rayMat, new Vector3(0, 180f, -(ang * Mathf.Rad2Deg - 90f)));
                foreach (var c in qb.GetComponents<Collider>()) Destroy(c);
            }
        }
        // 乗せた魂（馬の背）は後光・金の光を消す
        static void HideSoulGlow(GameObject g)
        {
            foreach (var nm in new[] { "halo", "gold", "後光" }) { var h = g.transform.Find(nm); if (h != null && h.gameObject.activeSelf) h.gameObject.SetActive(false); }
        }
        // アイテムを囲む金の輪（はじめて見たときに作る）
        void ItemRing(GameObject root, float a)
        {
            var r = root.transform.Find("金の輪");
            if (r == null)
            {
                var g = ModelFactory.MeshObj("金の輪", MeshKit.Torus(1.7f, 0.09f, 40, 8), root.transform, ModelFactory.Gold, Vector3.zero, Vector3.one, new Vector3(90f, 0, 0));
                g.name = "金の輪"; ModelFactory.GlowQ(g.transform, 0xffd060, 4.6f, 0.35f, Vector3.zero);
                r = g.transform;
            }
            r.localEulerAngles = new Vector3(90f, t * 40f, 0);
        }

        // ---- キー入力（R：やり直し、Enter：次へ） ----
        static bool KeyDown(string key)
        {
#if ENABLE_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current; if (k == null) return false;
            return key == "r" ? k.rKey.wasPressedThisFrame : key == "enter" ? (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) : false;
#else
            return key == "r" ? Input.GetKeyDown(KeyCode.R) : key == "enter" ? (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) : false;
#endif
        }

        // ============================================================
        //  モデルの差し替え（TaxiModelSet が空なら、コードで作った仮モデル）
        // ============================================================
        GameObject Spawn(GameObject prefab)
        {
            var g = Instantiate(prefab);
            foreach (var c in g.GetComponentsInChildren<Collider>()) Destroy(c);   // 当たり判定は距離で計算する
            float s = models != null ? models.scale : 1; g.transform.localScale *= s;
            var root = new GameObject(prefab.name + "_root"); g.transform.SetParent(root.transform, false);
            return root;
        }
        // モデルのいちばん長い辺を size にし、見た目の中心を原点に合わせる（モデルの原点がずれていても大丈夫）
        GameObject FitSize(GameObject root, float size)
        {
            var child = root.transform.GetChild(0);
            var rs = root.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return root;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float m = Mathf.Max(b.size.x, b.size.y, b.size.z); if (m < 1e-4f) return root;
            float k = size * (models != null ? models.scale : 1) / m;
            child.localScale *= k; child.localPosition = (child.localPosition - (b.center - root.transform.position)) * k;
            return root;
        }
        // 差し替えたモデルにも、動かす部品（顔・口・弱点・ランプ）を用意しておく。名前が同じ子があればそれを使う
        ModelFactory.PoliceModel WrapPolice(GameObject root)
        {
            var pm = new ModelFactory.PoliceModel { root = root };
            Transform Find(string n) { foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; return null; }
            pm.face = Find("face") ?? new GameObject("face").transform; if (pm.face.parent == null) pm.face.SetParent(root.transform, false);
            pm.mouth = Find("mouth") ?? new GameObject("mouth").transform; if (pm.mouth.parent == null) pm.mouth.SetParent(root.transform, false);
            var core = Find("core"); pm.core = core != null ? core.gameObject : new GameObject("core"); if (core == null) pm.core.transform.SetParent(root.transform, false);
            var r = Find("sirenRed"); var b = Find("sirenBlue");
            pm.siren = r != null && b != null ? new[] { r.gameObject, b.gameObject } : new GameObject[0];
            return pm;
        }
        ModelFactory.PoliceModel MakePolice(string type)
        {
            var pf = models == null ? null : type == "junsa" ? models.junsa : models.patochin;
            if (pf == null) return type == "junsa" ? ModelFactory.Junsa() : ModelFactory.Patochin();
            // β版：大きさと中心を自動でそろえる（巡査 2.3・パト提灯 2.5。当たりの大きさに合わせた。TaxiModels の Scale で全体を調整）
            return WrapPolice(FitSize(Spawn(pf), type == "junsa" ? 2.3f : 2.5f));
        }
        ModelFactory.PoliceModel MakeBossModel() => models != null && models.boss != null ? WrapPolice(Spawn(models.boss)) : ModelFactory.DaiKeibu();
        GameObject MakeGlove() => models != null && models.glove != null ? Spawn(models.glove) : ModelFactory.Glove();
        GameObject MakePellet() => models != null && models.pellet != null ? Spawn(models.pellet) : Pellet3D();
        GameObject MakeCuffs() => models != null && models.cuffs != null ? Spawn(models.cuffs) : ModelFactory.Cuffs();
        GameObject MakeCoin() => models != null && models.coin != null ? Spawn(models.coin) : ModelFactory.Coin();
        
        
        ModelFactory.ItemModel MakeItem(string kind)
        {
            Debug.Log($"[Item] kind = {kind}");

            if (models == null)
            {
                Debug.LogError("[Item] TaxiModelsが設定されていません！");
                return ModelFactory.Item(kind);
            }

            GameObject pf = null;

            if (kind == "water")
                pf = models.itemWater;
            else if (kind == "wind")
                pf = models.itemWind;
            else if (kind == "charm")
                pf = models.itemCharm;

            if (pf == null)
            {
                Debug.LogError($"[Item] {kind} のPrefabが設定されていません！");
                return ModelFactory.Item(kind);
            }

            Debug.Log($"[Item] 使用Prefab: {pf.name}");

            var root = Spawn(pf);

            return new ModelFactory.ItemModel
            {
                root = root,
                model = root.transform.GetChild(0),
                spin = null,
                smoke = null
            };
        }
        // ModelFactory.ItemModel MakeItem(string kind)
        // {
        //     var pf = models == null ? null : kind == "water" ? models.itemWater : kind == "wind" ? models.itemWind : models.itemCharm;
        //     if (pf == null) return ModelFactory.Item(kind);
        //     var root = Spawn(pf);
        //     return new ModelFactory.ItemModel { root = root, model = root.transform.GetChild(0), spin = null, smoke = null };
        // }
    }
}
