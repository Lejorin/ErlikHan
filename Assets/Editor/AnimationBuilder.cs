using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Dilimlenmiş şeritlerden clip'leri, ortak Player.controller'ı ve iki formun Override Controller'ını kurar.
    /// Var olan asset'ler silinmez, içleri güncellenir; böylece prefab ve sahnedeki bağlantılar kopmaz.
    /// </summary>
    public static class AnimationBuilder
    {
        private const string ControllerPath = KibirPaths.Animations + "/Player.controller";

        /// <returns>Güncellenen clip sayısı.</returns>
        public static int BuildAll()
        {
            int count = 0;
            foreach (string form in PlayerAnimations.Forms)
            {
                foreach (PlayerAnimations.State state in PlayerAnimations.States)
                {
                    if (BuildClip(form, state)) count++;
                }
            }

            AnimatorController controller = BuildController();
            foreach (string form in PlayerAnimations.Forms)
            {
                BuildOverride(controller, form);
            }
            AssetDatabase.SaveAssets();
            return count;
        }

        public static string OverridePath(string form)
        {
            return $"{KibirPaths.Animations}/Player_{form}.overrideController";
        }

        private static string ClipPath(string form, string state)
        {
            return $"{KibirPaths.Animations}/{form}_{state}.anim";
        }

        private static AnimationClip LoadClip(string form, string state)
        {
            return AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath(form, state));
        }

        private static bool BuildClip(string form, PlayerAnimations.State state)
        {
            Sprite[] frames = FramesFor(form, state.Name);
            if (frames.Length == 0)
            {
                Debug.LogError($"[Kibir] {form}_{state.Name} için kare bulunamadı, animasyon güncellenmedi.");
                return false;
            }

            AnimationClip clip = LoadClip(form, state.Name);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, ClipPath(form, state.Name));
            }

            clip.frameRate = state.FramesPerSecond;
            ObjectReferenceKeyframe[] keys = frames
                .Select((sprite, index) => new ObjectReferenceKeyframe { time = index / state.FramesPerSecond, value = sprite })
                .ToArray();
            AnimationUtility.SetObjectReferenceCurve(
                clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = state.Loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return true;
        }

        /// <summary>
        /// blue_jump'ın son karesi iniş kıvılcımıdır; zıplarken oynamasın diye land state'ine ayrılır.
        /// Beyaz formda iniş karesi yoktur, orada land sadece duruş karesidir.
        /// </summary>
        private static Sprite[] FramesFor(string form, string state)
        {
            bool landsWithSpark = form == "blue";
            if (state == PlayerAnimations.LandState)
            {
                return landsWithSpark ? LoadStrip(form, "jump").Reverse().Take(1).ToArray() : LoadStrip(form, "idle").Take(1).ToArray();
            }

            Sprite[] frames = LoadStrip(form, state);
            return landsWithSpark && state == "jump" && frames.Length > 1 ? frames.Take(frames.Length - 1).ToArray() : frames;
        }

        private static Sprite[] LoadStrip(string form, string state)
        {
            return SpriteSlicer.LoadFrames(PlayerStrips.PathOf($"{form}_{state}"));
        }

        /// <summary>Ortak controller beyaz clip'lerle kurulur; override'lar bunları kendi clip'leriyle değiştirir.</summary>
        private static AnimatorController BuildController()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            foreach (PlayerAnimations.State state in PlayerAnimations.States)
            {
                AnimatorState found = machine.states.Select(child => child.state).FirstOrDefault(s => s.name == state.Name);
                if (found == null) found = machine.AddState(state.Name);
                found.motion = LoadClip("white", state.Name);
            }
            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void BuildOverride(AnimatorController controller, string form)
        {
            string path = OverridePath(form);
            AnimatorOverrideController overrides = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
            if (overrides == null)
            {
                overrides = new AnimatorOverrideController(controller);
                AssetDatabase.CreateAsset(overrides, path);
            }

            overrides.runtimeAnimatorController = controller;
            List<KeyValuePair<AnimationClip, AnimationClip>> pairs = PlayerAnimations.States
                .Select(state => new KeyValuePair<AnimationClip, AnimationClip>(LoadClip("white", state.Name), LoadClip(form, state.Name)))
                .Where(pair => pair.Key != null && pair.Value != null)
                .ToList();
            overrides.ApplyOverrides(pairs);
            EditorUtility.SetDirty(overrides);
        }
    }
}
