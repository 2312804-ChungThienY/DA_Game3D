if (!UnityEditor.EditorApplication.isPlaying) throw new System.InvalidOperationException("Not in Play Mode");
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var player = UnityEngine.Object.FindFirstObjectByType<PlayerMotor>(UnityEngine.FindObjectsInactive.Include);
if (!player) throw new System.InvalidOperationException("Player missing");
var a = player.GetComponent<UnityEngine.Animator>();
var grip = player.GetComponent<PlayerMeleeVisual>()?.KnifeGrip;
var hand = a.GetBoneTransform(UnityEngine.HumanBodyBones.RightHand);
var sb = new System.Text.StringBuilder();
sb.AppendLine($"scene={scene.path} player={player.name} active={player.gameObject.activeInHierarchy} pos={player.transform.position}");
sb.AppendLine($"avatarHuman={a.avatar?.isHuman} valid={a.avatar?.isValid} initialized={a.isInitialized} speed={a.speed} state={a.GetCurrentAnimatorStateInfo(0).shortNameHash} normalized={a.GetCurrentAnimatorStateInfo(0).normalizedTime}");
sb.AppendLine($"hand={(hand ? hand.position.ToString() : "null")} grip={(grip ? grip.position.ToString() : "null")} gripParent={(grip ? grip.parent.name : "null")}");
if (grip) sb.AppendLine($"gripLocal={grip.localPosition.ToString("F6")} gripScale={grip.localScale.ToString("F6")} parentScale={grip.parent.lossyScale.ToString("F6")} parentWorld={grip.parent.position.ToString("F6")} prefabOverride={UnityEditor.PrefabUtility.IsPartOfPrefabInstance(grip.gameObject)}");
foreach (var r in player.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true)) sb.AppendLine($"renderer={r.name} enabled={r.enabled} active={r.gameObject.activeInHierarchy} bounds={r.bounds}");
var report = scene.path.Contains("03_GiengTroiChimLac")
    ? "docs/reports/An_Quaternius_C2_Play_2026-11-14.txt"
    : "docs/reports/An_Quaternius_C1_Play_2026-11-13.txt";
System.IO.File.WriteAllText(report,sb.ToString());
return $"wrote {report} animatorInitialized={a.isInitialized} renderers={player.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true).Length}";
