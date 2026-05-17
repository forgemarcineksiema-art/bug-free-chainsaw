using PabloMedellin.Core;
using PabloMedellin.Gameplay;
using PabloMedellin.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PabloMedellin.World
{
    public sealed class MiniMedellinGreyboxBuilder : MonoBehaviour
    {
        [SerializeField] private bool buildOnAwake = true;

        private Material barrioMaterial;
        private Material centroMaterial;
        private Material industrialMaterial;
        private Material routeMaterial;
        private Material haciendaMaterial;
        private MissionRuntimeBehaviour missionRuntime;

        private void Awake()
        {
            if (buildOnAwake && transform.childCount == 0)
            {
                Build();
            }
        }

        [ContextMenu("Build Greybox")]
        public void Build()
        {
            CreateMaterials();
            CreateLighting();
            CreateGround();
            missionRuntime = new GameObject("Mission Runtime").AddComponent<MissionRuntimeBehaviour>();
            MissionHud hud = CreateHud();
            missionRuntime.AttachHud(hud);

            GameObject player = CreatePlayer(new Vector3(-18f, 1f, -12f));
            GameObject vehicle = CreateVehicle(new Vector3(-10f, 0.7f, -7f));
            CreateContact(new Vector3(-15f, 1f, -8f));
            CreateCheckpoint(new Vector3(9f, 0.8f, -2f));
            CreateDelivery(new Vector3(23f, 0.8f, 9f));
            CreateCamera(player.transform);
            CreateRegionBlocks();

            Debug.Log("Mini-Medellin greybox built. Play First Route: contact -> vehicle -> checkpoint -> warehouse.");
        }

        private void CreateMaterials()
        {
            barrioMaterial = CreateMaterial("Barrio Concrete Heat", new Color(0.72f, 0.48f, 0.33f));
            centroMaterial = CreateMaterial("Centro Sun Gold", new Color(0.95f, 0.72f, 0.36f));
            industrialMaterial = CreateMaterial("Industrial Police Blue", new Color(0.22f, 0.31f, 0.42f));
            routeMaterial = CreateMaterial("Route Humid Green", new Color(0.28f, 0.45f, 0.31f));
            haciendaMaterial = CreateMaterial("Hacienda Shadow", new Color(0.38f, 0.27f, 0.21f));
        }

        private static Material CreateMaterial(string name, Color color)
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (material.shader == null)
            {
                material = new Material(Shader.Find("Standard"));
            }

            material.name = name;
            material.color = color;
            return material;
        }

        private void CreateLighting()
        {
            GameObject sun = new GameObject("Sun-Burnt Directional Light");
            sun.transform.SetParent(transform);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color(1f, 0.78f, 0.55f);
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.ambientLight = new Color(0.38f, 0.31f, 0.27f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.5f, 0.42f, 0.34f);
            RenderSettings.fogDensity = 0.012f;
        }

        private void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Mini-Medellin Macro Ground";
            ground.transform.SetParent(transform);
            ground.transform.position = new Vector3(3f, -0.15f, 0f);
            ground.transform.localScale = new Vector3(70f, 0.3f, 42f);
            ground.GetComponent<Renderer>().sharedMaterial = routeMaterial;
        }

        private GameObject CreatePlayer(Vector3 position)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Pablo Player Controller";
            player.transform.SetParent(transform);
            player.transform.position = position;
            CapsuleCollider capsule = player.GetComponent<CapsuleCollider>();
            if (Application.isPlaying)
            {
                Destroy(capsule);
            }
            else
            {
                DestroyImmediate(capsule);
            }
            player.AddComponent<CharacterController>();
            player.AddComponent<PlayerMotor>();
            player.AddComponent<InteractionController>();
            return player;
        }

        private GameObject CreateVehicle(Vector3 position)
        {
            GameObject vehicle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vehicle.name = "vehicle_sedan_01";
            vehicle.transform.SetParent(transform);
            vehicle.transform.position = position;
            vehicle.transform.localScale = new Vector3(2.2f, 0.8f, 4f);
            Rigidbody body = vehicle.AddComponent<Rigidbody>();
            body.mass = 1100f;
            vehicle.AddComponent<VehicleController>();
            VehicleSeat seat = vehicle.AddComponent<VehicleSeat>();
            SetPrivateField(seat, "driverSeat", vehicle.transform);
            SetPrivateField(seat, "missionRuntime", missionRuntime);
            vehicle.GetComponent<Renderer>().sharedMaterial = haciendaMaterial;
            return vehicle;
        }

        private void CreateContact(Vector3 position)
        {
            GameObject contact = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            contact.name = FirstRouteFactory.ContactTarget;
            contact.transform.SetParent(transform);
            contact.transform.position = position;
            ContactInteraction interaction = contact.AddComponent<ContactInteraction>();
            SetPrivateField(interaction, "missionRuntime", missionRuntime);
            contact.GetComponent<Renderer>().sharedMaterial = barrioMaterial;
        }

        private void CreateCheckpoint(Vector3 position)
        {
            GameObject checkpoint = GameObject.CreatePrimitive(PrimitiveType.Cube);
            checkpoint.name = FirstRouteFactory.CheckpointTarget;
            checkpoint.transform.SetParent(transform);
            checkpoint.transform.position = position;
            checkpoint.transform.localScale = new Vector3(7f, 1.4f, 1.2f);
            checkpoint.GetComponent<BoxCollider>().isTrigger = true;
            MissionTrigger trigger = checkpoint.AddComponent<MissionTrigger>();
            SetPrivateField(trigger, "missionRuntime", missionRuntime);
            SetPrivateField(trigger, "objectiveKind", ObjectiveKind.CrossCheckpoint);
            SetPrivateField(trigger, "targetId", FirstRouteFactory.CheckpointTarget);
            SetPrivateField(trigger, "requireVehicle", true);
            checkpoint.GetComponent<Renderer>().sharedMaterial = centroMaterial;
        }

        private void CreateDelivery(Vector3 position)
        {
            GameObject delivery = GameObject.CreatePrimitive(PrimitiveType.Cube);
            delivery.name = FirstRouteFactory.DeliveryTarget;
            delivery.transform.SetParent(transform);
            delivery.transform.position = position;
            delivery.transform.localScale = new Vector3(6f, 1.2f, 6f);
            delivery.GetComponent<BoxCollider>().isTrigger = true;
            MissionTrigger trigger = delivery.AddComponent<MissionTrigger>();
            SetPrivateField(trigger, "missionRuntime", missionRuntime);
            SetPrivateField(trigger, "objectiveKind", ObjectiveKind.DeliverCargo);
            SetPrivateField(trigger, "targetId", FirstRouteFactory.DeliveryTarget);
            SetPrivateField(trigger, "requireVehicle", true);
            delivery.GetComponent<Renderer>().sharedMaterial = industrialMaterial;
        }

        private void CreateCamera(Transform player)
        {
            GameObject cameraObject = new GameObject("Third Person Camera");
            cameraObject.transform.SetParent(transform);
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.transform.position = player.position + new Vector3(0f, 6f, -8f);
            camera.transform.LookAt(player.position + Vector3.up * 1.4f);
        }

        private void CreateRegionBlocks()
        {
            CreateRegionBlock("Barrio / Hills", new Vector3(-18f, 1f, -10f), new Vector3(12f, 2f, 9f), barrioMaterial);
            CreateRegionBlock("Medellin Centro", new Vector3(4f, 1f, -3f), new Vector3(14f, 2f, 10f), centroMaterial);
            CreateRegionBlock("Industrial / Warehouses", new Vector3(24f, 1f, 8f), new Vector3(15f, 2f, 10f), industrialMaterial);
            CreateRegionBlock("Periphery / Hacienda", new Vector3(-10f, 1f, 12f), new Vector3(14f, 2f, 8f), haciendaMaterial);
            CreateRegionBlock("Open Route Spine", new Vector3(6f, 0.1f, 2f), new Vector3(46f, 0.2f, 4f), routeMaterial);
        }

        private void CreateRegionBlock(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.SetParent(transform);
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
        }

        private MissionHud CreateHud()
        {
            GameObject canvasObject = new GameObject("Runtime HUD");
            canvasObject.transform.SetParent(transform);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            TMP_Text mission = CreateHudText(canvasObject.transform, "Mission Text", new Vector2(24f, -24f), new Vector2(520f, 260f));
            TMP_Text world = CreateHudText(canvasObject.transform, "World State Text", new Vector2(-24f, -24f), new Vector2(420f, 260f));
            world.alignment = TextAlignmentOptions.TopRight;

            MissionHud hud = canvasObject.AddComponent<MissionHud>();
            SetPrivateField(hud, "missionLabel", mission);
            SetPrivateField(hud, "worldStateLabel", world);
            return hud;
        }

        private static TMP_Text CreateHudText(Transform parent, string name, Vector2 anchoredPosition, Vector2 size)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent);
            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = anchoredPosition.x < 0f ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = anchoredPosition.x < 0f ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            TMP_Text label = textObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = 18f;
            label.color = new Color(1f, 0.92f, 0.78f);
            label.text = string.Empty;
            return label;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(target, value);
        }
    }
}
