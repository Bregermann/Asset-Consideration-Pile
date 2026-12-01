using System;
using System.Collections.Generic;
using AmazingAssets.CurvedWorld;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LunaWolf.CurvedWorldGallery
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class GalleryController : MonoBehaviour
    {
        public static readonly BendType[] Modes = {
            BendType.ClassicRunner_Z_Positive, BendType.LittlePlanet_Y, BendType.CylindricalTower_Z,
            BendType.CylindricalRolloff_Z, BendType.SpiralHorizontal_Z_Positive, BendType.SpiralHorizontalDouble_Z,
            BendType.SpiralHorizontalRolloff_Z, BendType.SpiralVertical_Z_Positive, BendType.SpiralVerticalDouble_Z,
            BendType.SpiralVerticalRolloff_Z, BendType.TwistedSpiral_Z_Positive
        };

        [SerializeField] CurvedWorldController bend;
        [SerializeField] Camera followCamera;
        [SerializeField] Material[] previewMaterials;
        [SerializeField] Camera secondCamera;
        [SerializeField] Transform bendScenery;
        CharacterController character;
        float weight = 1;
        float flow = 1;
        float intensity = 1;
        float pivot;
        float direction = 1;
        float vertical;
        bool animate;
        bool retro = true;
        bool split;
        string activeKeyword;
        public int Mode { get; private set; }
        public CurvedWorldController Bend => bend;

        public void Configure(CurvedWorldController controller, Camera camera, Camera alternate, Material[] materials, Transform scenery)
        {
            bend = controller;
            followCamera = camera;
            secondCamera = alternate;
            previewMaterials = materials;
            bendScenery = scenery;
        }

        void Awake()
        {
            character = GetComponent<CharacterController>();
            ClonePreviewMaterials();
            SelectMode(0);
        }

        void ClonePreviewMaterials()
        {
            if (bendScenery == null || previewMaterials == null)
                return;

            var copies = new Dictionary<Material, Material>();
            for (int i = 0; i < previewMaterials.Length; i++)
            {
                var original = previewMaterials[i];
                var copy = new Material(original);
                copies.Add(original, copy);
                previewMaterials[i] = copy;
            }

            foreach (var renderer in bendScenery.GetComponentsInChildren<Renderer>())
            {
                var slots = renderer.sharedMaterials;
                for (int i = 0; i < slots.Length; i++)
                    if (slots[i] != null && copies.TryGetValue(slots[i], out var copy))
                        slots[i] = copy;
                renderer.sharedMaterials = slots;
            }
        }

        void OnDestroy()
        {
            if (bendScenery == null || previewMaterials == null)
                return;
            foreach (var material in previewMaterials)
                Destroy(material);
        }

        public void SelectMode(int index)
        {
            Mode = (index + Modes.Length) % Modes.Length;
            if (!bend || previewMaterials == null) return;
            if (bend.enabled)
                bend.DisableBend();
            bend.bendType = Modes[Mode];
            bend.bendID = 1;
            bend.manualUpdate = true;
            bend.bendRotationAxisType = CurvedWorldController.AxisType.CustomNormalized;
            bend.bendRotationAxis = Vector3.forward;
            bend.EnableBend();
            string next = "CURVEDWORLD_BEND_TYPE_" + bend.bendType.ToString().ToUpperInvariant();
            foreach (Material material in previewMaterials)
            {
                if (!string.IsNullOrEmpty(activeKeyword)) material.DisableKeyword(activeKeyword);
                material.EnableKeyword(next);
                material.EnableKeyword("CW_BEND");
            }
            activeKeyword = next;
            ApplyBend();
        }

        void ApplyBend()
        {
            float amount = weight * intensity * direction;
            bend.bendPivotPointPosition = Mode == 10 ? Vector3.zero : new Vector3(0, 0, pivot);
            bend.bendRotationCenterPosition = new Vector3(14, 15, 18 + pivot);
            bend.bendRotationCenter2Position = new Vector3(-14, -15, -18 + pivot);
            bend.bendVerticalSize = -12 * amount;
            bend.bendHorizontalSize = 4 * amount;
            bend.bendVerticalOffset = bend.bendHorizontalOffset = 5;
            bend.bendCurvatureSize = -7 * amount;
            bend.bendCurvatureOffset = 3;
            bend.bendAngle = 9 * amount;
            bend.bendAngle2 = -9 * amount;
            bend.bendMinimumRadius = bend.bendMinimumRadius2 = 3;
            bend.bendRolloff = 7;
            bend.ManualUpdate();
        }

        void Update()
        {
            if (bend == null || followCamera == null) return;
            var keys = Keyboard.current;
            if (keys != null)
            {
                if (keys.rightBracketKey.wasPressedThisFrame) SelectMode(Mode + 1);
                if (keys.leftBracketKey.wasPressedThisFrame) SelectMode(Mode - 1);
                if (keys.equalsKey.wasPressedThisFrame) intensity = Mathf.Min(2, intensity + 0.2f);
                if (keys.minusKey.wasPressedThisFrame) intensity = Mathf.Max(0, intensity - 0.2f);
                if (keys.pageUpKey.isPressed && Mode != 10) pivot += 6 * Time.deltaTime;
                if (keys.pageDownKey.isPressed && Mode != 10) pivot -= 6 * Time.deltaTime;
                if (keys.vKey.wasPressedThisFrame) direction *= -1;
                if (keys.tKey.wasPressedThisFrame) animate = !animate;
                if (keys.commaKey.wasPressedThisFrame) flow = Mathf.Max(.25f, flow - .25f);
                if (keys.periodKey.wasPressedThisFrame) flow = Mathf.Min(4, flow + .25f);
                if (keys.pKey.wasPressedThisFrame)
                {
                    retro = !retro;
                    foreach (var material in previewMaterials) material.SetFloat("_Retro", retro ? 1 : 0);
                }
                if (keys.cKey.wasPressedThisFrame && secondCamera)
                {
                    split = !split;
                    secondCamera.enabled = split;
                    followCamera.rect = new Rect(0, 0, split ? 0.5f : 1, 1);
                }
                float x = (keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0);
                float z = (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0);
                if (character.isGrounded) vertical = keys.spaceKey.wasPressedThisFrame ? 7 : -2;
                vertical -= 20 * Time.deltaTime;
                Vector3 move = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1) * 5;
                character.Move((move + Vector3.up * vertical) * Time.deltaTime);
                if (transform.position.y < -5)
                {
                    character.enabled = false;
                    transform.position = Vector3.up * .12f;
                    character.enabled = true;
                    vertical = 0;
                }
            }
            weight = animate ? .70f + .30f * Mathf.Sin(Time.time * flow) : 1;
            ApplyBend();
        }

        public void SetPreviewIntensity(float value)
        {
            intensity = Mathf.Clamp(value, 0, 2);
            ApplyBend();
        }

        void LateUpdate()
        {
            if (followCamera == null) return;
            var p = transform.position;
            followCamera.transform.position = p + new Vector3(0, 3.7f, -7.0f);
            followCamera.transform.LookAt(p + new Vector3(0, 1.0f, 7.0f));
        }

        void OnGUI()
        {
            if (bend == null) return;
            GUI.Box(new Rect(15, 15, 490, 96), "");
            GUI.Label(new Rect(25, 23, 470, 18), $"{Mode + 1:00}/{Modes.Length:00}  {Modes[Mode].ToString().Replace('_', ' ')}");
            GUI.Label(new Rect(25, 43, 470, 18), "WASD move   Space jump   [ / ] mode   - / + intensity");
            GUI.Label(new Rect(25, 63, 470, 18), "PgUp/Dn pivot   V sign   T animate   , / . speed   P retro   C split");
            GUI.Label(new Rect(25, 83, 470, 18), $"Intensity {intensity:0.0}   Pivot {pivot:0.0}   Speed {flow:0.00}   Scenery bend only");
        }
    }
}
