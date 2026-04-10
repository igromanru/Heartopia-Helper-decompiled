using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HeartopiaMod;

public class HeartopiaComplete : MelonMod
{
	public struct INPUT
	{
		public int type;

		public InputUnion u;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct InputUnion
	{
		[FieldOffset(0)]
		public MOUSEINPUT mi;

		[FieldOffset(0)]
		public KEYBDINPUT ki;

		[FieldOffset(0)]
		public HARDWAREINPUT hi;
	}

	public struct MOUSEINPUT
	{
		public int dx;

		public int dy;

		public uint mouseData;

		public uint dwFlags;

		public uint time;

		public IntPtr dwExtraInfo;
	}

	public struct KEYBDINPUT
	{
		public ushort wVk;

		public ushort wScan;

		public uint dwFlags;

		public uint time;

		public IntPtr dwExtraInfo;
	}

	public struct HARDWAREINPUT
	{
		public uint uMsg;

		public ushort wParamL;

		public ushort wParamH;
	}

	public class PatrolData
	{
		public List<SerializableVector3> Points = new List<SerializableVector3>();
	}

	[Serializable]
	public class SerializableVector3
	{
		public float x;

		public float y;

		public float z;

		public SerializableVector3()
		{
		}

		public SerializableVector3(Vector3 v)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			x = v.x;
			y = v.y;
			z = v.z;
		}

		public Vector3 ToVector3()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Vector3(x, y, z);
		}
	}

	[Serializable]
	public class SerializableQuaternion
	{
		public float x;

		public float y;

		public float z;

		public float w;

		public SerializableQuaternion()
		{
		}

		public SerializableQuaternion(Quaternion q)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			x = q.x;
			y = q.y;
			z = q.z;
			w = q.w;
		}

		public Quaternion ToQuaternion()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return new Quaternion(x, y, z, w);
		}
	}

	[Serializable]
	public class CookingPatrolPoint
	{
		public SerializableVector3 Position;

		public SerializableQuaternion Rotation;

		public CookingPatrolPoint()
		{
		}

		public CookingPatrolPoint(Vector3 pos, Quaternion rot)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			Position = new SerializableVector3(pos);
			Rotation = new SerializableQuaternion(rot);
		}
	}

	[Serializable]
	public class TreeFarmPatrolPoint
	{
		public SerializableVector3 Position;

		public SerializableQuaternion Rotation;

		public TreeFarmPatrolPoint()
		{
		}

		public TreeFarmPatrolPoint(Vector3 pos, Quaternion rot)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			Position = new SerializableVector3(pos);
			Rotation = new SerializableQuaternion(rot);
		}
	}

	private class MenuNotification
	{
		public string Message;

		public Color Color;

		public float CreatedAt;

		public float ExpireAt;

		public float Duration;
	}

	public class CookingPatrolData
	{
		public List<CookingPatrolPoint> Points = new List<CookingPatrolPoint>();
	}

	public class TreeFarmPatrolData
	{
		public List<TreeFarmPatrolPoint> Points = new List<TreeFarmPatrolPoint>();
	}

	[Serializable]
	public class KeybindConfigData
	{
		public int keyToggleMenu;

		public int keyToggleRadar;

		public int keyAutoForaging;

		public int keyAuraFarm;

		public int keyAutoFish;

		public int keyAutoFishingTeleport;

		public int keyAutoCook;

		public int keyBypassUI;

		public int keyDisableAll;

		public int keyInspectPlayer;

		public int keyInspectMove;

		public int keyAutoRepair;

		public int keyAutoJoinFriend;

		public int keyJoinPublic;

		public int keyJoinMyTown;

		public int keyNoclip;

		public int keyAutoEat;

		public int keyAntiAfk;

		public int keyBypassOverlap;

		public int keyBirdVacuum;

		public int keyAutoSnow;

		public int keyGameSpeed1x;

		public int keyGameSpeed2x;

		public int keyGameSpeed5x;

		public int keyGameSpeed10x;

		public int keyEquipAxe;

		public int keyEquipNet;

		public int keyEquipRod;

		public float noclipSpeed;

		public float noclipBoostMultiplier;

		public float areaLoadDelay;

		public float resourceTeleportCooldown;

		public float resourceClickDuration;

		public float resourceAutoRepairPauseSeconds;

		public float gameSpeed;

		public bool customCameraFOVEnabled;

		public float cameraFOV;

		public float snowClickInterval;

		public float sculptIconClickInterval;

		public float cookingAutoSpeed;

		public float cookingWaitAtSpot;

		public float autoFishScanTimeout = -1f;

		public float autoFishTeleportDelay = -1f;

		public float autoFishFishShadowDetectRange = -1f;

		public float autoFishReelMaxDuration = -1f;

		public float autoFishReelHoldDuration = -1f;

		public float autoFishReelPauseDuration = -1f;

		public float insectCatchCooldown;

		public float insectScanRange;

		public int insectBatchSize = 3;

		public bool notificationsEnabled;

		public bool blockGameUiWhenMenuOpen;

		public bool autoClickStartEnabled;

		public int maxAutoEatAttempts;

		public bool showStatusOverlay;

		public bool hideIdEnabled;

		public bool antiAfkEnabled;

		public float antiAfkInterval;

		public int autoRepairType;

		public int autoEatFoodType;

		public bool repairTeleportBackEnabled;

		public bool collectEventResources;
	}

	[Serializable]
	public class UiThemeConfigData
	{
		public float uiAccentR;

		public float uiAccentG;

		public float uiAccentB;

		public float uiTextR;

		public float uiTextG;

		public float uiTextB;

		public float uiMainTabTextR;

		public float uiMainTabTextG;

		public float uiMainTabTextB;

		public float uiSubTabTextR;

		public float uiSubTabTextG;

		public float uiSubTabTextB;

		public float uiWindowR;

		public float uiWindowG;

		public float uiWindowB;

		public float uiPanelR;

		public float uiPanelG;

		public float uiPanelB;

		public float uiContentR;

		public float uiContentG;

		public float uiContentB;

		public float uiWindowAlpha;

		public float uiPanelAlpha;

		public float uiContentAlpha;
	}

	[Serializable]
	public class RadarConfigData
	{
		public int radarMarkerStyle;

		public bool priorityFiddlehead;

		public bool priorityTallMustard;

		public bool priorityBurdock;

		public bool priorityMustardGreens;
	}

	[Serializable]
	public class NamedCookingPatrolSave
	{
		public string Name;

		public List<CookingPatrolPoint> Points = new List<CookingPatrolPoint>();
	}

	[Serializable]
	public class UnifiedConfigData
	{
		public KeybindConfigData Keybinds = new KeybindConfigData();

		public UiThemeConfigData UiTheme = new UiThemeConfigData();

		public RadarConfigData Radar = new RadarConfigData();

		public PatrolData Patrol = new PatrolData();

		public TreeFarmPatrolData TreeFarmPatrol = new TreeFarmPatrolData();

		public List<NamedCookingPatrolSave> CookingPatrolSaves = new List<NamedCookingPatrolSave>();

		public List<CustomTeleportEntry> CustomTeleports = new List<CustomTeleportEntry>();
	}

	[Serializable]
	public class CustomTeleportEntry
	{
		public string name;

		public Vector3 position;
	}

	private class FarmLocation
	{
		public string Name;

		public Vector3 Position;

		public string Type;

		public FarmLocation(string name, Vector3 position, string type)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			Name = name;
			Position = position;
			Type = type;
		}
	}

	private enum AutoFarmState
	{
		Idle,
		ScanningForNodes,
		TeleportingToNode,
		Collecting,
		MovingToLocation,
		LoadingArea,
		WaitingForNodes,
		WaitingForPriorityArea
	}

	private enum TreeFarmState
	{
		Idle,
		EquipAxe,
		WaitAfterEquip,
		TeleportToPoint,
		WaitAfterTeleport,
		ChopAtPoint,
		WaitNextPoint
	}

	private enum LobbyJoinState
	{
		Idle,
		OpenRoomPanel,
		SelectFriendTab,
		RefreshAndRetry,
		ClickFriendJoin,
		SelectMyTownTab,
		ClickMyTownJoin
	}

	private enum AuraFarmMode
	{
		Both,
		TreeOnly,
		BushOnly
	}

	private enum AuraTargetKind
	{
		Unknown,
		Tree,
		Stone,
		Bush
	}

	private sealed class AuraTargetInfo
	{
		public uint OwnerNetId;

		public uint ResourceNetId;

		public ulong TargetNetId;

		public uint LevelResourceId;

		public AuraTargetKind Kind;

		public string Source = string.Empty;
	}

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoGetRootDomainDelegate();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoThreadAttachDelegate(IntPtr domain);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoImageLoadedDelegate([MarshalAs(UnmanagedType.LPStr)] string name);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoClassFromNameDelegate(IntPtr image, [MarshalAs(UnmanagedType.LPStr)] string nameSpace, [MarshalAs(UnmanagedType.LPStr)] string className);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoClassGetMethodFromNameDelegate(IntPtr klass, [MarshalAs(UnmanagedType.LPStr)] string name, int paramCount);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoClassGetFieldFromNameDelegate(IntPtr klass, [MarshalAs(UnmanagedType.LPStr)] string name);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void MonoFieldGetValueDelegate(IntPtr obj, IntPtr field, IntPtr valuePtr);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoFieldGetValueObjectDelegate(IntPtr domain, IntPtr field, IntPtr obj);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoRuntimeInvokeDelegate(IntPtr method, IntPtr obj, IntPtr parameters, ref IntPtr exc);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoObjectUnboxDelegate(IntPtr obj);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoStringNewDelegate(IntPtr domain, [MarshalAs(UnmanagedType.LPStr)] string text);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoStringToUtf8Delegate(IntPtr monoString);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void MonoFreeDelegate(IntPtr memory);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoObjectGetClassDelegate(IntPtr obj);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int MonoClassIsValueTypeDelegate(IntPtr klass);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoClassGetParentDelegate(IntPtr klass);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate UIntPtr MonoArrayLengthDelegate(IntPtr array);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoArrayAddrWithSizeDelegate(IntPtr array, int size, UIntPtr index);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoArrayNewDelegate(IntPtr domain, IntPtr eclass, UIntPtr n);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoClassVtableDelegate(IntPtr domain, IntPtr klass);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void MonoFieldStaticGetValueDelegate(IntPtr vtable, IntPtr field, IntPtr valuePtr);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate IntPtr MonoObjectNewDelegate(IntPtr domain, IntPtr klass);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void MonoRuntimeObjectInitDelegate(IntPtr obj);

	private KeyCode keyToggleMenu = (KeyCode)277;

	private KeyCode keyToggleRadar;

	private KeyCode keyAutoForaging;

	private KeyCode keyAuraFarm;

	private KeyCode keyAutoFish;

	private KeyCode keyAutoFishingTeleport;

	private KeyCode keyAutoCook;

	private KeyCode keyBypassUI;

	private KeyCode keyDisableAll;

	private KeyCode keyInspectPlayer;

	private KeyCode keyInspectMove;

	private KeyCode keyAutoRepair;

	private KeyCode keyAutoJoinFriend;

	private KeyCode keyJoinPublic;

	private KeyCode keyJoinMyTown;

	private KeyCode keyNoclip;

	private KeyCode keyAutoEat;

	private KeyCode keyAntiAfk;

	private KeyCode keyBypassOverlap;

	private KeyCode keyBirdVacuum;

	private KeyCode keyGameSpeed1x;

	private KeyCode keyGameSpeed2x;

	private KeyCode keyGameSpeed5x;

	private KeyCode keyGameSpeed10x;

	private KeyCode keyEquipAxe;

	private KeyCode keyEquipNet;

	private KeyCode keyEquipRod;

	private string keyBindingActive = "";

	private float keyBindAssignedAt = -999f;

	private float lastNotificationCheck;

	private const float NOTIFICATION_CHECK_INTERVAL = 2f;

	private const uint WM_KEYDOWN = 256u;

	private const uint WM_KEYUP = 257u;

	private const uint WM_LBUTTONDOWN = 513u;

	private const uint WM_LBUTTONUP = 514u;

	private const uint KEYEVENTF_KEYUP = 2u;

	private const uint MOUSEEVENTF_LEFTDOWN = 2u;

	private const uint MOUSEEVENTF_LEFTUP = 4u;

	private const int MK_LBUTTON = 1;

	private const int VK_ESCAPE = 27;

	private const int VK_F = 70;

	private AutoFishLogic autoFishLogic;

	private AutoFishFarm autoFishFarm;

	private bool autoFishFarmAutoStopEnabled;

	private int autoFishFarmAutoStopHours;

	private int autoFishFarmAutoStopMinutes;

	private int autoFishFarmAutoStopSeconds;

	private string autoFishFarmAutoStopHoursInput = "0";

	private string autoFishFarmAutoStopMinutesInput = "0";

	private string autoFishFarmAutoStopSecondsInput = "0";

	private float autoFishFarmAutoStopAt = -1f;

	private bool autoFishTeleportEnabled;

	private List<Vector3> patrolPoints = new List<Vector3>();

	private bool isPatrolActive;

	private float waitAtSpot = 0.3f;

	private object patrolCoroutine;

	private List<CookingPatrolPoint> cookingPatrolPoints = new List<CookingPatrolPoint>();

	private float cookingWaitAtSpot = 0.3f;

	private bool isCookingPatrolActive;

	private object cookingPatrolCoroutine;

	private string cookingPatrolSaveName = "";

	private Vector2 cookingPatrolSaveScrollPos = Vector2.zero;

	private bool antiAfkEnabled;

	private float antiAfkInterval = 25f;

	private float lastAntiAfkPulseAt = -999f;

	private float antiAfkMouseDownClearAt;

	private float antiAfkMouseHoldClearAt;

	private int autoRepairType;

	private readonly string[] autoRepairOptions = new string[2] { "Repair Kit", "Crafty Repair Kit" };

	private readonly string[] autoRepairKeys = new string[2] { "toolrestorer_toolrestorer_1", "toolrestorer_toolrestorer_2" };

	private bool autoRepairDropdownOpen;

	private bool repairTeleportBackEnabled = true;

	private const string AUTO_EAT_FOOD_KEY = "food_bluejam";

	private int autoEatFoodType;

	private readonly string[] autoEatFoodOptions = new string[7] { "Bad Food", "Blue Jam", "Rasp Jam", "Mix Jam", "Bake Mushroom", "Salad", "Any Food" };

	private readonly string[] autoEatFoodKeys = new string[7] { "food_badfood", "food_bluejam", "food_raspjam", "food_mixjam", "food_bakemushroom", "food_salad", "food_" };

	private bool autoEatFoodDropdownOpen;

	private const string BAG_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/top_right_layout@go@t/menu_bar@go/bag@go@btn@frame";

	private const string BAG_PANEL_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)";

	private const string USE_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/tip@w@t/operate@go/operate1@btn";

	private const string CLOSE_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/close@btn";

	private const string SCROLL_CONTENT_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/bag1@unbreakscroll/Content";

	private const string INTERACT_PROMPT_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn";

	private const string LOGIN_PANEL_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)";

	private const string LOGIN_ROOM_PANEL_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)";

	private const string START_GAME_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)/AniRoot@queueanimation/startGame@btn";

	private const string ROOM_ENTRY_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)/AniRoot@queueanimation/room@btn";

	private const string FRIEND_TAB_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)/AniRoot/popup/content/background/tab_bg/tabBar@w/tab@list/Viewport/Content/friend@w/cell@btn";

	private const string ROOM_REFRESH_BUTTON_PATH = "GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)/AniRoot/popup/content/background/refresh@btn";

	private bool isRepairing;

	private int repairStep;

	private float stepTimer;

	private int scrollAttempts;

	private bool isAutoRepairRunning;

	private int autoRepairUseCount;

	private int repairUsesTarget = 1;

	private bool autoRepairWaiting;

	private float autoRepairWaitTimer;

	private float autoRepairWaitDuration = 20f;

	private bool lastStartWasAutoRepair;

	private const int MAX_SCROLL_ATTEMPTS = 30;

	private bool isAutoEating;

	private int autoEatStep;

	private float autoEatStepTimer;

	private int autoEatScrollAttempts;

	private int autoEatAttempts;

	private bool autoEatForceSingleUse;

	private float resourceAutoRepairPauseSeconds = 20f;

	private float resourceRepairPauseUntil;

	private float lastRepairTriggerTime = -999f;

	private float repairTeleportBackDistance = 2.5f;

	private int maxAutoEatAttempts = 10;

	private readonly string[] workPaths = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_danger@list/CommonIconForCookDanger(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go" };

	private static GameObject cachedLocalPlayer = null;

	private static float lastLocalPlayerCheckTime = -999f;

	private const float LOCAL_PLAYER_CACHE_INTERVAL = 1f;

	public static HeartopiaComplete Instance;

	private static Harmony harmonyInstance;

	public static bool OverridePlayerPosition;

	public static Vector3 OverridePosition;

	private static readonly Vector2[] cookMoveDirections = (Vector2[])(object)new Vector2[4]
	{
		new Vector2(1f, 0f),
		new Vector2(0f, 1f),
		new Vector2(-1f, 0f),
		new Vector2(0f, -1f)
	};

	public static bool OverrideCameraPosition;

	public static Vector3 CameraOverridePos;

	public static Quaternion CameraOverrideRot;

	private int cameraOverrideFramesRemaining;

	public static bool OverridePlayerRotation = false;

	public static Quaternion PlayerOverrideRot = Quaternion.identity;

	private int playerRotationFramesRemaining;

	private bool themeInitialized;

	private GUIStyle themeWindowStyle;

	private GUIStyle themePanelStyle;

	private GUIStyle themeContentStyle;

	private GUIStyle themeSidebarButtonStyle;

	private GUIStyle themeSidebarButtonActiveStyle;

	private GUIStyle themePrimaryButtonStyle;

	private GUIStyle themeDangerButtonStyle;

	private GUIStyle themeTopTabStyle;

	private GUIStyle themeTopTabActiveStyle;

	private List<Texture2D> themeTextures = new List<Texture2D>();

	private Texture2D uiCircleTexture;

	private Texture2D uiHueTexture;

	private Texture2D uiSvTexture;

	private float uiPickerHueCached = -1f;

	private Material radarLineMaterial;

	private Material radarFillMaterial;

	private readonly List<GameObject> radarCleanupMarkers = new List<GameObject>(64);

	private readonly List<int> radarCleanupTrackedIds = new List<int>(64);

	private readonly List<GameObject> radarDestroyBuffer = new List<GameObject>(64);

	private bool showMenu = true;

	private bool notificationsEnabled = true;

	private bool hideIdEnabled = true;

	private bool blockGameUiWhenMenuOpen = true;

	private bool showStatusOverlay;

	private float blockInputReleaseUntil;

	private List<MenuNotification> menuNotifications = new List<MenuNotification>();

	private bool eventSystemBlockedByMenu;

	private bool eventSystemPrevEnabled = true;

	private EventSystem blockedEventSystem;

	private List<GameObject> meteorList = new List<GameObject>();

	private bool showMeteorESP;

	private Rect windowRect = new Rect(120f, 50f, 1060f, 680f);

	private float targetWindowHeight = 680f;

	private float targetWindowWidth = 1060f;

	private int selectedTab;

	private bool wasMouseOverMenuLastFrame;

	private int teleportFramesRemaining;

	private Vector3 lastKnownPosition;

	private bool monitorPosition;

	private List<FarmLocation> farmLocations = new List<FarmLocation>
	{
		new FarmLocation("Black Truffle Spawn", new Vector3(272.1f, 12.7f, 98.2f), "mushroom"),
		new FarmLocation("Oyster Spawn", new Vector3(-139.8f, 21.3f, 205.2f), "mushroom"),
		new FarmLocation("Penny Bun Spawn", new Vector3(176.9f, 25.9f, 59.8f), "mushroom"),
		new FarmLocation("ShiiTake Spawn", new Vector3(57f, 18.3f, -131.5f), "mushroom"),
		new FarmLocation("Button Spawn", new Vector3(-156.3f, 18.8f, -115.2f), "mushroom"),
		new FarmLocation("Fiddlehead Event Area", new Vector3(229.782f, 11.404f, 48.837f), "event_fiddlehead"),
		new FarmLocation("Tall Mustard Event Area", new Vector3(-125.213f, 11.729f, 290.797f), "event_tall_mustard"),
		new FarmLocation("Mustard Greens Event Area", new Vector3(-58.984f, 11.035f, -155.413f), "event_mustard_greens"),
		new FarmLocation("Burdock Event Area", new Vector3(-211.599f, 29.916f, 35.416f), "event_burdock"),
		new FarmLocation("Big Blueberry Field", new Vector3(-114.2f, 20.1f, 142f), "blueberry"),
		new FarmLocation("Raspberry Field", new Vector3(-162.2f, 23.6f, 86.2f), "redberry"),
		new FarmLocation("Mandarin Spawn", new Vector3(-109f, 20.9f, -102.2f), "mandarintree"),
		new FarmLocation("Apple Spawn", new Vector3(-15.539f, 21.24f, 121.592f), "appletree"),
		new FarmLocation("Apple Spawn 2", new Vector3(70.028f, 19.804f, -97.92f), "appletree"),
		new FarmLocation("Ore Spawn 1", new Vector3(104.52f, 20.347f, -112.503f), "ore"),
		new FarmLocation("Ore Spawn 2", new Vector3(83.704f, 20.47f, 121.494f), "ore"),
		new FarmLocation("Ore Spawn 3", new Vector3(-168.193f, 21.477f, 80.902f), "ore"),
		new FarmLocation("Stone Spawn 1", new Vector3(-97.534f, 19.109f, -99.113f), "stone"),
		new FarmLocation("Stone Spawn 2", new Vector3(-97.636f, 20.626f, 112.683f), "stone"),
		new FarmLocation("Stone Spawn 3", new Vector3(98.994f, 25.601f, 89.411f), "stone"),
		new FarmLocation("Tree Spawn", new Vector3(136.2f, 20.252f, -68.811f), "tree"),
		new FarmLocation("Rare Tree Spawn", new Vector3(93.626f, 18.635f, -112.966f), "raretree"),
		new FarmLocation("Rare Tree Spawn 2", new Vector3(-50.454f, 22.314f, -63.417f), "raretree"),
		new FarmLocation("Rare Tree Spawn 3", new Vector3(-108.954f, 25.088f, 49.249f), "raretree"),
		new FarmLocation("Rare Tree Spawn 4", new Vector3(41.253f, 25.317f, 76.247f), "raretree")
	};

	private Vector3[] houseLocations = (Vector3[])(object)new Vector3[11]
	{
		new Vector3(-96.76f, 19.4f, -69.73f),
		new Vector3(-117f, 20.04f, -36.88f),
		new Vector3(-114.41f, 23.1f, 2.27f),
		new Vector3(-125.37f, 22.55f, 57.64f),
		new Vector3(-89.48f, 20.37f, 113.6f),
		new Vector3(-51.02f, 20.5f, 111.9f),
		new Vector3(-1.32f, 23.96f, 91.48f),
		new Vector3(52.89f, 21.45f, 93.46f),
		new Vector3(88.98f, 22.17f, 58.11f),
		new Vector3(90.69f, 21.95f, 18.2f),
		new Vector3(86.92f, 22.03f, -38.49f)
	};

	private Vector3[] animalCareLocations = (Vector3[])(object)new Vector3[8]
	{
		new Vector3(187.12148f, 25.393492f, 30.365686f),
		new Vector3(165.35306f, 24.739582f, -91.25646f),
		new Vector3(-0.40101618f, 13.28f, -149.19249f),
		new Vector3(-128.86902f, 18.01554f, -134.11234f),
		new Vector3(-186.06908f, 19.758656f, -40.702568f),
		new Vector3(-141.521f, 26.897f, 98.54287f),
		new Vector3(-124.4017f, 22.439999f, 209.72852f),
		new Vector3(-92.957405f, 23.451353f, -14.424409f)
	};

	private string[] animalCareLocationNames = new string[8] { "Deer Care", "Panda Care", "Sea Otter Care", "Alpaca Care", "Fox Care", "Ferret Care", "Capybara Care", "Bunny Care" };

	private Dictionary<string, Vector3> fastTravelLocations = new Dictionary<string, Vector3>
	{
		{
			"Black Truffle Spawn",
			new Vector3(272.1f, 12.7f, 98.2f)
		},
		{
			"Oyster Spawn",
			new Vector3(-139.8f, 21.3f, 205.2f)
		},
		{
			"Penny Bun Spawn",
			new Vector3(176.9f, 25.9f, 59.8f)
		},
		{
			"ShiiTake Spawn",
			new Vector3(57f, 18.3f, -131.5f)
		},
		{
			"Button Spawn",
			new Vector3(-156.3f, 18.8f, -115.2f)
		},
		{
			"Big Blueberry Field",
			new Vector3(-114.2f, 20.1f, 142f)
		}
	};

	private Dictionary<string, Vector3> npcLocations = new Dictionary<string, Vector3>
	{
		{
			"Dorothee (Clothing)",
			new Vector3(-15.9f, 33.7f, 19.1f)
		},
		{
			"Bob (Furniture)",
			new Vector3(-6.5f, 33.5f, 17.9f)
		},
		{
			"Massimo (Town) (Cooking)",
			new Vector3(-12f, 31.6f, 43.2f)
		},
		{
			"Vanya (Fishing)",
			new Vector3(26.5f, 31.8f, 36.5f)
		},
		{
			"Naniwa (Insect Catching)",
			new Vector3(50f, 28.7f, 10.5f)
		},
		{
			"Blanc (Gardening)",
			new Vector3(33.8f, 30.7f, -18f)
		},
		{
			"Baily J (Bird Watching)",
			new Vector3(11f, 37.1f, 6.5f)
		},
		{
			"Mrs.Joan (Pet Caring)",
			new Vector3(2.7f, 33.7f, 8.9f)
		},
		{
			"Ka Ching (General Store)",
			new Vector3(-62.3f, 28f, 60.5f)
		},
		{
			"Doris (Rain/Snowfall)",
			new Vector3(-60f, 30.5f, 3.4f)
		},
		{
			"Doris (Meteor Shower)",
			new Vector3(6f, 22.9f, 199.4f)
		}
	};

	private List<KeyValuePair<string, Vector3>> cachedNpcTeleportEntries = new List<KeyValuePair<string, Vector3>>();

	private float nextNpcTeleportRefreshTime;

	private Dictionary<string, int> cachedNpcTeleportIds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	private bool npcTeleportIdCacheReady;

	private string npcTeleportIdResolveStatus = string.Empty;

	private float nextNpcTeleportIdRetryTime;

	private float nextNpcTeleportDebugLogTime;

	private string npcTeleportStatus = "Not Ready";

	private Dictionary<string, Vector3> eventLocations = new Dictionary<string, Vector3>
	{
		{
			"Bug Catching",
			new Vector3(7.2f, 22.8f, 183.6f)
		},
		{
			"Fishing",
			new Vector3(-46.4f, 10.7f, -134.1f)
		},
		{
			"Bird Watching",
			new Vector3(-19.4f, 12.3f, -126.9f)
		},
		{
			"Yello Duck Jump Puzzle Challenge",
			new Vector3(-184f, 10.7f, -159.7f)
		},
		{
			"Bubble Machine Challenge",
			new Vector3(-155.8f, 10.8f, -162.4f)
		}
	};

	private Vector2 fastTravelScrollPosition;

	private Vector2 tabScrollPos = Vector2.zero;

	private int settingsSubTab;

	private float uiAccentR = 0.36f;

	private float uiAccentG = 0.7f;

	private float uiAccentB = 0.98f;

	private float uiTextR = 0.95f;

	private float uiTextG = 0.97f;

	private float uiTextB = 0.99f;

	private float uiMainTabTextR = 0.75f;

	private float uiMainTabTextG = 0.82f;

	private float uiMainTabTextB = 0.9f;

	private float uiSubTabTextR = 0.53f;

	private float uiSubTabTextG = 0.59f;

	private float uiSubTabTextB = 0.67f;

	private float uiWindowR = 0.055f;

	private float uiWindowG = 0.065f;

	private float uiWindowB = 0.085f;

	private float uiPanelR = 0.075f;

	private float uiPanelG = 0.085f;

	private float uiPanelB = 0.11f;

	private float uiContentR = 0.095f;

	private float uiContentG = 0.11f;

	private float uiContentB = 0.14f;

	private float uiWindowAlpha = 0.94f;

	private float uiPanelAlpha = 0.9f;

	private float uiContentAlpha = 0.86f;

	private int uiThemeColorTarget;

	private bool uiThemePickerOpen;

	private string uiThemeHexInput = "#5CB2FA";

	private int teleportSubTab;

	private int radarSubTab;

	private int radarMarkerStyle;

	private Vector3 homePosition = Vector3.zero;

	private bool homePositionSet;

	private Vector3 autoHomePosition = Vector3.zero;

	private bool autoHomePositionValid;

	private uint autoHomeNetId;

	private float autoHomeResolveNextAt;

	private string autoHomeStatus = "Auto home: resolving...";

	private bool autoFarmEnabled;

	private bool autoCookEnabled;

	private bool bypassEnabled;

	private bool birdVacuumEnabled;

	private float gameSpeed = 1f;

	private Vector3 lastPlayerVelocity = Vector3.zero;

	private Vector3 jumpBoostStartPos = Vector3.zero;

	private Vector3 jumpBoostTargetPos = Vector3.zero;

	private bool customCameraFOVEnabled;

	private float cameraFOV = 60f;

	private float originalFOV = -1f;

	private float liveCameraFOVBase = -1f;

	private float lastAppliedCustomCameraFOV = -1f;

	private Camera mainCamera;

	private bool cookingCleanupMode;

	private const float cookingPlayerAlertRadius = 25f;

	private float lastPlayerDetectionCheckAt = -999f;

	private float cookingAutoSpeed = 7f;

	private bool cookingPatrolEnabled;

	private bool cookingPanelClosed;

	private float cookingPanelClosedTime;

	private int cookMoveKeyIndex = -1;

	private float cookMoveKeyStartTime;

	private bool cookMovementEnabled;

	private bool inputManagerSearched;

	private object cachedInputManager;

	private MethodInfo cachedSendMoveMethod;

	private float lastConfirmClickTime = -999f;

	private float lastCookingTimerSeenAt = -999f;

	private float cookingTakeoutSafetyDelay = 0.55f;

	private float lastCookRefreshClickAt = -999f;

	private float lastCookConfirmClickAt = -999f;

	private readonly List<Image> cookImageScanBuffer = new List<Image>(256);

	private float nextCookingCleanupScanAt;

	private bool lastCookingCleanupResult;

	private float nextSimulatedFKeyClearAt;

	private float nextSimulatedFKeyUpClearAt;

	private int autoCookLoopTicks;

	private float lastAutoCookHeartbeatAt = -999f;

	private string lastAutoCookException;

	private bool autoCookAutoStopEnabled;

	private int autoCookAutoStopHours;

	private int autoCookAutoStopMinutes;

	private int autoCookAutoStopSeconds;

	private string autoCookAutoStopHoursInput = "0";

	private string autoCookAutoStopMinutesInput = "0";

	private string autoCookAutoStopSecondsInput = "0";

	private float autoCookAutoStopAt = -1f;

	private int autoFarmSubTab;

	private int automationSubTab;

	private int selfSubTab;

	private int pendingToolEquipType;

	private float pendingToolEquipUntil;

	private float nextToolEquipAttemptAt;

	private GameObject cachedPlayerObject;

	private float cachedNearestPlayerDistance = 999f;

	private float nextNearestPlayerDistanceRefreshAt;

	private bool enablePlayerDetection;

	private bool treeFarmEnabled;

	private List<TreeFarmPatrolPoint> treeFarmPoints = new List<TreeFarmPatrolPoint>();

	private int treeFarmCurrentIndex;

	private TreeFarmState treeFarmState;

	private float treeFarmNextActionAt;

	private int treeFarmChopSent;

	private int treeFarmNoPromptAttempts;

	private int treeFarmChopPressCount = 3;

	private float treeFarmChopPressGap = 0.5f;

	private float lastAutoSwingTime;

	private float swingCooldown = 1.2f;

	private bool awaitingSwingConfirm;

	private float swingConfirmDeadline;

	private int swingConfirmStartAnimHash;

	private bool swingConfirmStartBtnInteract;

	private readonly string swingButtonPath = "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_sand_swing@go@w/root_visible@go/swing@btn";

	private float treeFarmArrivalDelay = 3f;

	private float treeFarmNextLocationWait = 1.5f;

	private string treeFarmStatus = "Idle";

	private bool treeFarmUseHardcoded;

	private bool autoSnowEnabled;

	private float snowClickInterval = 0.02f;

	private float lastSnowClickTime;

	private int snowClickCount;

	private KeyCode autoSnowHotkey;

	private bool isListeningForAutoSnowHotkey;

	private Queue<GameObject> snowWidgetQueue = new Queue<GameObject>();

	private bool autoSculptureIconRapidEnabled;

	private float sculptIconClickInterval = 0.05f;

	private float lastSculptIconClickTime;

	private bool autoBuyEnabled;

	private int autoBuySubState;

	private Vector3 autoBuySavedPosition = Vector3.zero;

	private int autoBuyCurrentIngredientIndex;

	private int autoBuyPurchasedCount;

	private int autoBuyMaxPerIngredient = 50;

	private float autoBuyStepTimer;

	private float autoBuyPopupCloseRetryAt;

	private float autoBuyPopupSlowScanAt;

	private float nextAutoBuyLogicTime;

	private bool tipManagerReflectionInitialized;

	private Type cachedTipManagerType;

	private Type cachedAlertRewardPanelType;

	private PropertyInfo cachedTipInstanceProp;

	private MethodInfo cachedGetTipByTypeMethod;

	private MethodInfo cachedGetTipGenericMethod;

	private MethodInfo cachedCloseTipGenericMethod;

	private MethodInfo cachedAlertPanelClearMethod;

	private FieldInfo cachedTipPanelField;

	private float autoBuyShopWaitStartedAt;

	private int autoBuyStoreSelectRetryCount;

	private float autoBuyPreviousGameSpeed = 1f;

	private bool autoBuyForcedGameSpeed;

	private int autoBuyShopScrollStep = -1;

	private readonly Vector3 autoBuyTargetPos = new Vector3(-12.574f, 31.572f, 43.554f);

	private readonly Vector3 autoBuyNearbyPos = new Vector3(-12.692f, 31.599f, 39.133f);

	private readonly string[] autoBuyIngredientsMatch = new string[14]
	{
		"Springday Brown Sugar", "Salsa Sauce", "Pasteurized Egg", "Meat", "Red Bean", "Egg", "Milk", "Rice Flour", "Tea Leaves", "Cooking Oil",
		"Matcha Powder", "Cheese", "Butter", "Coffee Beans"
	};

	private static readonly Vector3[] RockPositions = (Vector3[])(object)new Vector3[20]
	{
		new Vector3(-31.7f, 20.1f, 115.2f),
		new Vector3(-10.3f, 21.4f, 107.6f),
		new Vector3(15.3f, 21.5f, 102.1f),
		new Vector3(47.9f, 21f, 96.7f),
		new Vector3(66.9f, 21.8f, 91.5f),
		new Vector3(66.7f, 20.5f, 138.9f),
		new Vector3(16.4f, 21.4f, 146.2f),
		new Vector3(-47.1f, 20f, 166.1f),
		new Vector3(-133.4f, 21.5f, 63.9f),
		new Vector3(-83.9f, 20.4f, 120.6f),
		new Vector3(-130.2f, 22.4f, 41.2f),
		new Vector3(-177f, 21.4f, 47.4f),
		new Vector3(-123.9f, 21.8f, -2f),
		new Vector3(-125.6f, 20f, -17.9f),
		new Vector3(-119.1f, 19.9f, -45.2f),
		new Vector3(-109.2f, 19.1f, -64f),
		new Vector3(-95.9f, 20f, -79.4f),
		new Vector3(95.9f, 23.4f, 70.6f),
		new Vector3(142.1f, 23f, 66f),
		new Vector3(97.4f, 22.7f, 50.6f)
	};

	private static readonly Vector3[] OrePositions = (Vector3[])(object)new Vector3[20]
	{
		new Vector3(-152.3f, 21f, -86.1f),
		new Vector3(-131.3f, 19.2f, -70.4f),
		new Vector3(-169.3f, 19.9f, -34.2f),
		new Vector3(-145.2f, 20.2f, -16.8f),
		new Vector3(-175f, 20.4f, 6.4f),
		new Vector3(-144.1f, 20.7f, 28f),
		new Vector3(-178.4f, 21.4f, 66.3f),
		new Vector3(-98.6f, 20.3f, 171f),
		new Vector3(-74.1f, 20.1f, 149.6f),
		new Vector3(-26.9f, 20f, 161.5f),
		new Vector3(-22.6f, 20.1f, 131.4f),
		new Vector3(21.2f, 21.6f, 146.2f),
		new Vector3(35.3f, 21.2f, 127.2f),
		new Vector3(80.8f, 20.5f, 135.8f),
		new Vector3(141.5f, 23.1f, 78.5f),
		new Vector3(142f, 23.2f, 27.8f),
		new Vector3(130.8f, 21.6f, -6.6f),
		new Vector3(141.6f, 21.9f, -37.9f),
		new Vector3(110.5f, 20.9f, -63.4f),
		new Vector3(115.4f, 20.6f, -106.7f)
	};

	private static readonly Vector3[] TreePositions = (Vector3[])(object)new Vector3[47]
	{
		new Vector3(139.7f, 21.7f, -44.3f),
		new Vector3(144.5f, 22.2f, -42.1f),
		new Vector3(145.2f, 22.3f, -44.1f),
		new Vector3(141.8f, 21.8f, -49.3f),
		new Vector3(152.2f, 21.2f, -50f),
		new Vector3(156.8f, 21f, -38.4f),
		new Vector3(161.7f, 21f, -35.7f),
		new Vector3(160.8f, 21.1f, -32.6f),
		new Vector3(178.4f, 21.7f, -6.1f),
		new Vector3(183.2f, 22.5f, -13.3f),
		new Vector3(198.2f, 17.5f, -23.4f),
		new Vector3(200.2f, 17.3f, -22f),
		new Vector3(198.9f, 17.6f, -17.1f),
		new Vector3(171.6f, 21.3f, 6.5f),
		new Vector3(183.9f, 24.2f, 16f),
		new Vector3(190.4f, 24.1f, 22.4f),
		new Vector3(190.4f, 25.9f, 30.1f),
		new Vector3(170.449f, 20.501f, -39.699f),
		new Vector3(174.855f, 20.99f, -36.675f),
		new Vector3(173.392f, 20.41f, -46.537f),
		new Vector3(173.176f, 20.615f, -48.654f),
		new Vector3(179.145f, 20.299f, -46.644f),
		new Vector3(183.923f, 19.96f, -37.363f),
		new Vector3(191.932f, 17.834f, -46.321f),
		new Vector3(195.248f, 17.604f, -38.141f),
		new Vector3(197.057f, 17.686f, -41.829f),
		new Vector3(198.403f, 17.369f, -44.197f),
		new Vector3(198.888f, 17.338f, -39.695f),
		new Vector3(203.974f, 15.249f, -39.667f),
		new Vector3(209.787f, 12.042f, -49.71f),
		new Vector3(190.39f, 19.568f, -19.386f),
		new Vector3(196.372f, 19.753f, 7.629f),
		new Vector3(197.307f, 23.185f, 14.063f),
		new Vector3(198.85f, 23.215f, 12.024f),
		new Vector3(206.653f, 22.93f, 12.314f),
		new Vector3(211.267f, 22.288f, 15.947f),
		new Vector3(209.34f, 22.75f, 19.16f),
		new Vector3(204.159f, 23.431f, 21.673f),
		new Vector3(207.259f, 23.441f, 33.904f),
		new Vector3(204.171f, 23.436f, 36.241f),
		new Vector3(207.511f, 23.013f, 40.964f),
		new Vector3(197.897f, 27.291f, 32.53f),
		new Vector3(196.316f, 26.262f, 38.628f),
		new Vector3(191.472f, 24.962f, 48.498f),
		new Vector3(194.644f, 24.92f, 52.629f),
		new Vector3(193.433f, 25.541f, 54.969f),
		new Vector3(190.077f, 25.667f, 55.608f)
	};

	private static readonly Vector3[] RareTreePositions = (Vector3[])(object)new Vector3[8]
	{
		new Vector3(-91.5f, 20.4f, -83.1f),
		new Vector3(-64.1f, 20.4f, -68.5f),
		new Vector3(-123.1f, 27.3f, 100.8f),
		new Vector3(56f, 23.7f, -70.4f),
		new Vector3(-106.8f, 25.4f, 60.7f),
		new Vector3(55.8f, 25.4f, 73.9f),
		new Vector3(75.3f, 22.5f, 87.5f),
		new Vector3(84.2f, 18.5f, -114.4f)
	};

	private static readonly Vector3[] AppleTreePositions = (Vector3[])(object)new Vector3[27]
	{
		new Vector3(141.7f, 22.9f, 74.7f),
		new Vector3(113.1f, 22.9f, 40.1f),
		new Vector3(141.4f, 22.9f, 18f),
		new Vector3(106f, 22.9f, 0.9f),
		new Vector3(105.5f, 21.5f, -14.9f),
		new Vector3(92.8f, 21.8f, -20.3f),
		new Vector3(131.1f, 21.4f, -41.9f),
		new Vector3(92.4f, 21.7f, -44.3f),
		new Vector3(109.2f, 21.4f, -52.8f),
		new Vector3(73.2f, 20.6f, -78f),
		new Vector3(75.1f, 20.6f, -90.3f),
		new Vector3(18.3f, 21.6f, 146.7f),
		new Vector3(36.3f, 20.6f, 115.9f),
		new Vector3(43.7f, 20.5f, 98.5f),
		new Vector3(67.2f, 20.9f, 94.4f),
		new Vector3(-16.1f, 22.9f, 103f),
		new Vector3(8.5f, 23.2f, 97.2f),
		new Vector3(28.7f, 22.7f, 96.4f),
		new Vector3(75.5f, 20.7f, 93.4f),
		new Vector3(63.2f, 20.6f, 139.7f),
		new Vector3(94.2f, 22.3f, 55.6f),
		new Vector3(98.1f, 23.1f, 75.3f),
		new Vector3(97.4f, 22.9f, 46.3f),
		new Vector3(94.2f, 22.4f, 29.1f),
		new Vector3(94.7f, 22.6f, 6.3f),
		new Vector3(84.7f, 20.8f, -65.5f),
		new Vector3(125.1f, 21.2f, -89.6f)
	};

	private static readonly Vector3[] OrangeTreePositions = (Vector3[])(object)new Vector3[27]
	{
		new Vector3(-107.4f, 19.1f, -67f),
		new Vector3(-139.3f, 19.4f, -105.9f),
		new Vector3(-159.4f, 20.2f, -64.3f),
		new Vector3(-120.4f, 20.2f, -29.9f),
		new Vector3(-123.6f, 20.2f, -22.8f),
		new Vector3(-125.4f, 21.4f, -8.9f),
		new Vector3(-121.1f, 22.2f, -6.1f),
		new Vector3(-174f, 20.4f, 9.2f),
		new Vector3(-155.7f, 20.8f, 30.5f),
		new Vector3(-127.4f, 23f, 40.5f),
		new Vector3(-131.6f, 22f, 69.8f),
		new Vector3(-131.2f, 22.3f, 76.4f),
		new Vector3(-95.8f, 20.6f, 118.4f),
		new Vector3(-81.6f, 20.7f, 118.4f),
		new Vector3(-67.1f, 20.4f, 139.4f),
		new Vector3(-32.8f, 20.2f, 160.3f),
		new Vector3(-36.1f, 20.2f, 115.5f),
		new Vector3(-56.5f, 20.2f, 120.4f),
		new Vector3(-65.5f, 21f, 120.2f),
		new Vector3(-93.7f, 20.1f, 166.9f),
		new Vector3(-114.2f, 20.3f, 128.9f),
		new Vector3(-177.1f, 21.6f, 38.8f),
		new Vector3(-126.4f, 22f, 23.5f),
		new Vector3(-117.3f, 19.9f, -50.6f),
		new Vector3(-134.5f, 19.2f, -66.4f),
		new Vector3(-94.2f, 19.6f, -89.1f),
		new Vector3(-92.8f, 19.3f, -95.2f)
	};

	private Dictionary<int, float> treeCooldowns = new Dictionary<int, float>();

	private Dictionary<int, float> rareTreeCooldowns = new Dictionary<int, float>();

	private Dictionary<int, float> appleTreeCooldowns = new Dictionary<int, float>();

	private Dictionary<int, float> orangeTreeCooldowns = new Dictionary<int, float>();

	private Dictionary<int, float> treeHideUntil = new Dictionary<int, float>();

	private Dictionary<int, float> rareTreeHideUntil = new Dictionary<int, float>();

	private Dictionary<int, float> appleTreeHideUntil = new Dictionary<int, float>();

	private Dictionary<int, float> orangeTreeHideUntil = new Dictionary<int, float>();

	private float treeCooldownDuration = 300f;

	private float rareTreeCooldownDuration = 600f;

	private float appleTreeCooldownDuration = 300f;

	private float orangeTreeCooldownDuration = 300f;

	private float treeHideDelay = 10f;

	private Random instanceRng = new Random();

	private bool autoResourceFarmEnabled;

	private bool farmRocks;

	private bool farmOres;

	private bool farmTrees = true;

	private bool farmRareTrees;

	private bool farmAppleTrees;

	private bool farmOrangeTrees;

	public Dictionary<int, float> rockCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> oreCooldowns = new Dictionary<int, float>();

	public Dictionary<int, float> treeCooldowns_res = new Dictionary<int, float>();

	public Dictionary<int, float> rareTreeCooldowns_res = new Dictionary<int, float>();

	public Dictionary<int, float> appleTreeCooldowns_res = new Dictionary<int, float>();

	public Dictionary<int, float> orangeTreeCooldowns_res = new Dictionary<int, float>();

	public Dictionary<int, float> rockHideUntil = new Dictionary<int, float>();

	public Dictionary<int, float> oreHideUntil = new Dictionary<int, float>();

	public Dictionary<int, float> treeHideUntil_res = new Dictionary<int, float>();

	public Dictionary<int, float> rareTreeHideUntil_res = new Dictionary<int, float>();

	public Dictionary<int, float> appleTreeHideUntil_res = new Dictionary<int, float>();

	public Dictionary<int, float> orangeTreeHideUntil_res = new Dictionary<int, float>();

	public float rockCooldownDuration = 300f;

	public float oreCooldownDuration = 300f;

	public float treeCooldownDuration_res = 300f;

	public float rareTreeCooldownDuration_res = 600f;

	public float appleTreeCooldownDuration_res = 300f;

	public float orangeTreeCooldownDuration_res = 300f;

	private float nextLiveResourceCooldownSyncAt;

	private float liveResourceCooldownSyncInterval = 1f;

	private List<Vector3> resourceMarkerPositions = new List<Vector3>();

	private readonly List<Vector3> resourceMarkerBuffer = new List<Vector3>(512);

	private int currentResourceMarkerIndex;

	private bool resourceMarkersNeedShuffle = true;

	private HashSet<int> visitedResourceMarkerIndices = new HashSet<int>();

	private int lastResourceMarkerCount;

	private bool isResourceFarmTeleport;

	private bool autoResourceFarmAutoStopEnabled;

	private int autoResourceFarmAutoStopHours;

	private int autoResourceFarmAutoStopMinutes;

	private int autoResourceFarmAutoStopSeconds;

	private string autoResourceFarmAutoStopHoursInput = "0";

	private string autoResourceFarmAutoStopMinutesInput = "0";

	private string autoResourceFarmAutoStopSecondsInput = "0";

	private float autoResourceFarmAutoStopAt = -1f;

	private bool resourceJustArrived;

	private float resourceArrivalTime;

	private float lastResourceTeleportTime;

	private Vector3 resourceStartPosition = Vector3.zero;

	private bool hasResourceStartPosition;

	private bool isResourceReturningToStart;

	private float resourceTeleportCooldown = 3f;

	private float resourceClickDuration = 1f;

	private float resourceArrivalDelay = 0.5f;

	private int fKeySimFrame;

	private int resourceClickCount;

	private bool resourceWaitingForEquip;

	private float resourceWaitingForEquipUntil;

	private int resourceEquipAttempts;

	private const int resourceEquipMaxAttempts = 3;

	public static bool SimulateFKeyHeld = false;

	public static bool SimulateFKeyDown = false;

	public static bool SimulateFKeyUp = false;

	private bool noclipEnabled;

	private float noclipSpeed = 10f;

	private float noclipBoostMultiplier = 2f;

	private float saved_autoFishScanTimeout = -1f;

	private float saved_autoFishTeleportDelay = -1f;

	private float saved_autoFishFishShadowDetectRange = -1f;

	private float saved_autoFishReelMaxDuration = -1f;

	private float saved_autoFishReelHoldDuration = -1f;

	private float saved_autoFishReelPauseDuration = -1f;

	private GameObject cachedToastTextObj;

	private string lastDetectedToast = "";

	private string lastKnownEnergyDisplay = "100/100";

	private float lastKnownEnergyRatio = 1f;

	private float lastToastCheckAt;

	private const float TOAST_CHECK_INTERVAL = 0.25f;

	private bool bypassOverlapEnabled;

	private bool bypassOverlapPatched;

	private Harmony bypassHarmony;

	private static bool bypassOverlapEnabledStatic = false;

	private bool autoJoinFriendEnabled;

	private bool autoClickStartEnabled;

	private bool lobbyJoinInProgress;

	private bool lobbyJoinIsMyTown;

	private LobbyJoinState lobbyJoinState;

	private float lobbyJoinNextActionAt;

	private int lobbyJoinRefreshAttempts;

	private float lobbyNextAutoJoinAttemptAt;

	private float lobbyNextAutoStartClickAt;

	private string lobbyAutoJoinStatus = "Idle";

	private float nextFarmTime;

	private float nextCookTime;

	private readonly float farmPeriod = 1f;

	private GameObject cacheStatusAnim;

	private GameObject cacheCookUI;

	private GameObject cacheSkeletonBody;

	private string lastLoggedInteractSpriteName = string.Empty;

	private float nextInteractSpriteDebugAt;

	private bool collectMushrooms = true;

	private bool collectBerries = true;

	private bool collectEventResources = true;

	private bool collectOther;

	private GameObject radarContainer;

	public bool isRadarActive;

	private bool showMushroomRadar;

	private bool showOysterMushroomRadar;

	private bool showButtonMushroomRadar;

	private bool showPennyBunRadar;

	private bool showShiitakeRadar;

	private bool showTruffleRadar;

	private bool radarMushroomsDropdownOpen;

	private bool radarBerriesDropdownOpen;

	private bool radarEventsDropdownOpen;

	private bool radarResourcesDropdownOpen;

	private bool radarTreesDropdownOpen;

	private bool radarMiscDropdownOpen;

	private bool showFiddleheadRadar;

	private bool showTallMustardRadar;

	private bool showBurdockRadar;

	private bool showMustardGreensRadar;

	private bool showBlueberryRadar;

	private bool showRaspberryRadar;

	private bool showStoneRadar;

	private bool showOreRadar;

	private bool showBubbleRadar;

	public bool showInsectRadar;

	public bool showFishShadowRadar;

	private bool showMeteorRadar;

	private bool showRadarGuiOverlay;

	private bool showTreeRadar;

	private bool showRareTreeRadar;

	private bool showAppleTreeRadar;

	private bool showOrangeTreeRadar;

	private float lastScanTime;

	private const float scanInterval = 2f;

	private const float blueberryRadarRange = 80f;

	private const float raspberryRadarRange = 80f;

	private Dictionary<GameObject, GameObject> markerToTarget = new Dictionary<GameObject, GameObject>();

	private Dictionary<int, GameObject> trackedObjectMarkers = new Dictionary<int, GameObject>();

	private HashSet<string> loggedUnknownForageMeshNames = new HashSet<string>();

	public static List<string> discoveredItems = new List<string>();

	public static Dictionary<string, List<Transform>> slotCache = new Dictionary<string, List<Transform>>();

	private string selectedBulkItemID = "";

	private Vector2 bulkSelectorScrollPos = Vector2.zero;

	private Dictionary<int, float> blueberryCooldowns = new Dictionary<int, float>();

	private Dictionary<int, float> blueberryHideUntil = new Dictionary<int, float>();

	private Dictionary<int, float> blueberryJustCollected = new Dictionary<int, float>();

	private float blueberryCooldownDuration = 125f;

	private const float blueberryHideDelay = 10f;

	private const float blueberryCollectDelay = 4f;

	private Button lastBlueberryButton;

	private Action blueberryCollectListener;

	private Dictionary<int, float> raspberryCooldowns = new Dictionary<int, float>();

	private Dictionary<int, float> raspberryHideUntil = new Dictionary<int, float>();

	private Dictionary<int, float> raspberryJustCollected = new Dictionary<int, float>();

	private float raspberryCooldownDuration = 125f;

	private const float raspberryHideDelay = 10f;

	private const float raspberryCollectDelay = 4f;

	private Button lastRaspberryButton;

	private Action raspberryCollectListener;

	private bool autoFarmActive;

	private string autoFarmStatus = "Idle";

	private float autoFarmTimer;

	private bool autoFarmAutoStopEnabled;

	private int autoFarmAutoStopHours;

	private int autoFarmAutoStopMinutes;

	private int autoFarmAutoStopSeconds;

	private string autoFarmAutoStopHoursInput = "0";

	private string autoFarmAutoStopMinutesInput = "0";

	private string autoFarmAutoStopSecondsInput = "0";

	private float autoFarmAutoStopAt = -1f;

	private int currentLocationIndex;

	private AutoFarmState farmState;

	private Vector3 lastNodePosition = Vector3.zero;

	private Dictionary<Vector3, float> recentlyVisitedNodes = new Dictionary<Vector3, float>();

	private const float nodeVisitCooldown = 15f;

	private bool autoCollectClickedSinceArrival;

	private int cameraRotationAttempts;

	private const int maxCameraRotationAttempts = 3;

	private float cameraStuckDisplayTimer;

	private float areaLoadDelay = 4f;

	private bool priorityOysterMushroom;

	private bool priorityButtonMushroom;

	private bool priorityPennyBun;

	private bool priorityShiitake;

	private bool priorityTruffle;

	private bool priorityFiddlehead;

	private bool priorityTallMustard;

	private bool priorityBurdock;

	private bool priorityMustardGreens;

	private bool priorityBlueberry;

	private bool priorityRaspberry;

	private bool priorityBubble;

	private bool priorityInsect;

	private List<Vector3> activePriorityLocations = new List<Vector3>();

	private Dictionary<Vector3, float> priorityLocationCooldowns = new Dictionary<Vector3, float>();

	private float priorityRecheckTimer;

	private Vector3? currentPriorityLocation;

	private Vector3? lastFoundPriorityNodeLocation;

	private bool lastTeleportWasPriorityLocation;

	private Dictionary<string, Vector3> priorityLocations = new Dictionary<string, Vector3>
	{
		{
			"Oyster Mushroom",
			new Vector3(36.603138f, 26.140745f, 212.39085f)
		},
		{
			"Button Mushroom",
			new Vector3(-219.81989f, 12.863783f, 6.995692f)
		},
		{
			"Penny Bun",
			new Vector3(175.89377f, 25.673292f, 55.985367f)
		},
		{
			"Shiitake",
			new Vector3(-66.63026f, 14.248707f, -169.89787f)
		},
		{
			"Black Truffle",
			new Vector3(258.11917f, 13.1247f, 95.18241f)
		},
		{
			"Fiddlehead",
			new Vector3(229.782f, 11.404f, 48.837f)
		},
		{
			"Tall Mustard",
			new Vector3(-125.213f, 11.729f, 290.797f)
		},
		{
			"Burdock",
			new Vector3(-211.599f, 29.916f, 35.416f)
		},
		{
			"Mustard Greens",
			new Vector3(-58.984f, 11.035f, -155.413f)
		},
		{
			"Blueberry",
			new Vector3(-135.8885f, 23.15401f, 86.081604f)
		},
		{
			"Raspberry",
			new Vector3(-124.78083f, 19.10137f, -113.568375f)
		}
	};

	private Vector3[] blueberryPositions = (Vector3[])(object)new Vector3[72]
	{
		new Vector3(-5.86f, 23.17f, 99.33f),
		new Vector3(-14.15f, 22.26f, 105.27f),
		new Vector3(-28.76f, 20.56f, 113.32f),
		new Vector3(-40.26f, 20.28f, 115.89f),
		new Vector3(-58.97f, 20.68f, 117.67f),
		new Vector3(-65.91f, 20.14f, 123.47f),
		new Vector3(-78.43f, 20.29f, 121.14f),
		new Vector3(-93.45f, 20.52f, 118.26f),
		new Vector3(21.94f, 22.14f, 98.96f),
		new Vector3(37.23f, 20.74f, 100.19f),
		new Vector3(47.98f, 21.6f, 94.41f),
		new Vector3(64.27f, 21f, 94.7f),
		new Vector3(76.87f, 20.5f, 97.59f),
		new Vector3(80.03f, 20.47f, 108.47f),
		new Vector3(74.95f, 20.64f, 137.79f),
		new Vector3(45.61f, 20.67f, 141.06f),
		new Vector3(24.01f, 21.66f, 146.53f),
		new Vector3(9.77f, 21.48f, 147.94f),
		new Vector3(-23.05f, 20.09f, 158.1f),
		new Vector3(-44.83f, 19.96f, 164.72f),
		new Vector3(97.88f, 22.73f, 52.9f),
		new Vector3(100.22f, 22.88f, 43.81f),
		new Vector3(97.27f, 23.1f, 67.74f),
		new Vector3(121.26f, 23.08f, 84.34f),
		new Vector3(137.91f, 23.15f, 82.24f),
		new Vector3(142.78f, 22.95f, 63.66f),
		new Vector3(123.6f, 22.89f, 43.15f),
		new Vector3(96.94f, 22.82f, 28.91f),
		new Vector3(97.84f, 22.82f, 18.08f),
		new Vector3(97.85f, 22.83f, 7.06f),
		new Vector3(103.39f, 22.97f, 1.14f),
		new Vector3(110.07f, 21.81f, -11.87f),
		new Vector3(124.84f, 22.04f, -4.28f),
		new Vector3(93.88f, 21.75f, -22.81f),
		new Vector3(89.69f, 21.88f, -30.47f),
		new Vector3(93.98f, 21.57f, -41.11f),
		new Vector3(89.38f, 20.78f, -58.92f),
		new Vector3(82.51f, 20.87f, -63.06f),
		new Vector3(75.68f, 20.65f, -76.41f),
		new Vector3(76.12f, 20.53f, -86.39f),
		new Vector3(-102.05f, 19.36f, -70.15f),
		new Vector3(-96.11f, 19.69f, -77.12f),
		new Vector3(-91.35f, 19.47f, -92.45f),
		new Vector3(-111.74f, 19.18f, -60.99f),
		new Vector3(-117.23f, 19.84f, -54.52f),
		new Vector3(-118.64f, 19.95f, -42.71f),
		new Vector3(-120.71f, 20.37f, -28.66f),
		new Vector3(-123.18f, 19.91f, -26.54f),
		new Vector3(-127.92f, 21.14f, -3.41f),
		new Vector3(-129.59f, 20.66f, 27.85f),
		new Vector3(-132.93f, 21.48f, 48.36f),
		new Vector3(-131.08f, 21.88f, 66.78f),
		new Vector3(-132.79f, 21.7f, 75.47f),
		new Vector3(-135.89f, 23.12f, 86.09f),
		new Vector3(-16.93f, 20.17f, 140.75f),
		new Vector3(-68.31f, 20.36f, 143.23f),
		new Vector3(-82.89f, 20.23f, 159.33f),
		new Vector3(-97.04f, 20.14f, 165.01f),
		new Vector3(-116.84f, 20.05f, 148.01f),
		new Vector3(-112.68f, 20.21f, 124.94f),
		new Vector3(-105.49f, 20.18f, 119.81f),
		new Vector3(31.73f, 21.5f, 124.29f),
		new Vector3(141.92f, 23.06f, 24.95f),
		new Vector3(141.98f, 22.85f, 8.89f),
		new Vector3(149.34f, 20.9f, -25.04f),
		new Vector3(126.56f, 21.47f, -57.81f),
		new Vector3(109.28f, 21.17f, -61.6f),
		new Vector3(112.94f, 20.65f, -109.74f),
		new Vector3(-125.76f, 21.13f, 5.11f),
		new Vector3(-123.9f, 21.98f, 19.82f),
		new Vector3(5.07f, 23.09f, 97.91f),
		new Vector3(127.5f, 21.23f, -84.44f)
	};

	private Vector3[] raspberryPositions = (Vector3[])(object)new Vector3[17]
	{
		new Vector3(-168.1f, 20.1f, -44.82f),
		new Vector3(-159.86f, 19.99f, -60.52f),
		new Vector3(-135.03f, 18.95f, -70.75f),
		new Vector3(-198.25f, 21.78f, -71.53f),
		new Vector3(-124.88f, 19.07f, -113.42f),
		new Vector3(-106.8f, 19.11f, -104.88f),
		new Vector3(-153.52f, 20.7f, -15.07f),
		new Vector3(-173.6f, 20.71f, -7.49f),
		new Vector3(-189.19f, 20.02f, 8.1f),
		new Vector3(-176.01f, 20.65f, 12.34f),
		new Vector3(-201.96f, 19.37f, -18.05f),
		new Vector3(-159.2f, 20.92f, 30.83f),
		new Vector3(-178.5f, 21.6f, 43.58f),
		new Vector3(-193.46f, 23.25f, 38.61f),
		new Vector3(-177.76f, 21.35f, 68.47f),
		new Vector3(-163.76f, 21.49f, 79.07f),
		new Vector3(-160.83f, 19.05f, -103.41f)
	};

	private List<CustomTeleportEntry> customTeleportList = new List<CustomTeleportEntry>();

	private string customTeleportName = "My Place";

	private string customTPX = "0";

	private string customTPY = "0";

	private string customTPZ = "0";

	private bool auraFarmEnabled;

	private bool auraFarmMethodsReady;

	private bool auraFarmDebugLogs;

	private AuraFarmMode auraFarmMode = AuraFarmMode.BushOnly;

	private float auraScanInterval = 0.15f;

	private float auraPerTargetCooldown = 0.35f;

	private float auraEnableWarmup;

	private float auraEnabledAt;

	private float auraLastScanAt;

	private float auraLastEmptyStateLogAt;

	private float auraNextTickAt;

	private int auraLastTargetCount;

	private int auraTotalTreeHits;

	private int auraTotalStoneHits;

	private int auraTotalBushPicks;

	private uint auraLastDetectedResourceNetId;

	private uint auraLastDetectedOwnerNetId;

	private ulong auraLastDetectedTargetNetId;

	private string auraLastError = string.Empty;

	private readonly HashSet<uint> auraOwnerTargetBuffer = new HashSet<uint>();

	private readonly Dictionary<uint, AuraTargetInfo> auraTargetInfoByOwnerId = new Dictionary<uint, AuraTargetInfo>();

	private readonly Dictionary<uint, float> auraNextAllowedByOwnerId = new Dictionary<uint, float>();

	private const float AuraDirectScanRadius = 8f;

	private static readonly string[] auraPreferredAssemblyNameFragments = new string[4] { "Assembly-CSharp", "Il2CppAssembly-CSharp", "XDT", "Game" };

	private static readonly string[] auraExcludedAssemblyNamePrefixes = new string[11]
	{
		"Unity", "System", "mscorlib", "netstandard", "Mono.", "MelonLoader", "0Harmony", "Harmony", "Newtonsoft", "Il2Cppmscorlib",
		"Il2CppSystem"
	};

	private Type auraResourceProtocolManagerType;

	private Type auraInteractSystemType;

	private Type auraEntityHelperType;

	private Type auraEntityUtilType;

	private Type auraEntitiesType;

	private Type auraAxeCheckerType;

	private Type auraSelectPriorityInfoType;

	private Type auraCollectableObjectComponentType;

	private Type auraCollectableBushComponentType;

	private Type auraDynamicBushComponentType;

	private Type auraLevelObjectManagerType;

	private Type auraLevelObjectTagType;

	private Type auraCylinderType;

	private MethodInfo auraSendPickBushMethod;

	private MethodInfo auraSendAttackTreeMethod;

	private MethodInfo auraSendHitStoneMethod;

	private MethodInfo auraInteractSystemGetInstanceMethod;

	private MethodInfo auraInteractSystemGetPlayerMethod;

	private FieldInfo auraInteractSystemInstanceField;

	private MethodInfo auraInteractSystemGetTargetListMethod;

	private MethodInfo auraAxeCheckerPhysicalSelectMethod;

	private MethodInfo auraEntityHelperGetTargetListMethod;

	private MethodInfo auraEntityHelperGetLevelObjectOwnerMethod;

	private MethodInfo auraEntityHelperGetLevelObjectMethod;

	private MethodInfo auraEntityUtilGetEntityMethod;

	private MethodInfo auraEntityUtilGetSelfPlayerEntityMethod;

	private MethodInfo auraEntityUtilGetLevelObjectMethod;

	private MethodInfo auraEntitiesSphereQueryEntitiesMethod;

	private MethodInfo auraLevelObjectManagerCylinderOverlapNonAllocMethod;

	private FieldInfo auraCollectableObjectResTypeField;

	private PropertyInfo auraCollectableObjectResTypeProperty;

	private FieldInfo auraEntityNetIdField;

	private PropertyInfo auraEntityNetIdProperty;

	private FieldInfo auraEntityPositionField;

	private PropertyInfo auraEntityPositionProperty;

	private FieldInfo auraEntityRotationField;

	private PropertyInfo auraEntityRotationProperty;

	private FieldInfo auraLevelObjectNetIdField;

	private PropertyInfo auraLevelObjectNetIdProperty;

	private FieldInfo auraLevelObjectOwnerNetIdField;

	private PropertyInfo auraLevelObjectOwnerNetIdProperty;

	private FieldInfo auraLevelObjectResourceIdField;

	private PropertyInfo auraLevelObjectResourceIdProperty;

	private PropertyInfo auraLevelObjectManagerInstanceProperty;

	private FieldInfo auraInteractSystemCurrentTargetField;

	private FieldInfo auraInteractSystemFocusLevelObjectsField;

	private FieldInfo auraInteractSystemSelectedField;

	private FieldInfo auraInteractSystemInteractCylinderField;

	private PropertyInfo auraInteractSystemCurrentTargetProperty;

	private PropertyInfo auraInteractSystemFocusLevelObjectsProperty;

	private PropertyInfo auraInteractSystemSelectedProperty;

	private PropertyInfo auraInteractSystemInteractCylinderProperty;

	private PropertyInfo auraInteractSystemPlayerProperty;

	private FieldInfo auraAxeCheckerInstanceField;

	private PropertyInfo auraAxeCheckerInstanceProperty;

	private FieldInfo auraCylinderCenterField;

	private PropertyInfo auraCylinderCenterProperty;

	private FieldInfo auraCylinderRadiusField;

	private PropertyInfo auraCylinderRadiusProperty;

	private FieldInfo auraCylinderHeightField;

	private PropertyInfo auraCylinderHeightProperty;

	private FieldInfo auraSelectPriorityInfoShapeField;

	private PropertyInfo auraSelectPriorityInfoShapeProperty;

	private FieldInfo[] auraInteractTargetCandidateFields = Array.Empty<FieldInfo>();

	private PropertyInfo[] auraInteractTargetCandidateProperties = Array.Empty<PropertyInfo>();

	private bool auraMonoApiReady;

	private IntPtr auraMonoRootDomain = IntPtr.Zero;

	private IntPtr auraMonoSendPickBushMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSendAttackTreeMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSendHitStoneMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractGetInstanceMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractSystemClassPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractCurrentTargetFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractFocusLevelObjectsFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractSelectedFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractGetPlayerMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractCanCollectionInteractionMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractCurrentHandholdInteractMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractSelectPriorityLengthFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoInteractSelectPriorityInfoArrayFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoEntityHelperGetLevelObjectOwnerMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoAxeCheckerClassPtr = IntPtr.Zero;

	private IntPtr auraMonoAxeCheckerInstanceFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoAxeCheckerPhysicalSelectMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectPriorityInfoClassPtr = IntPtr.Zero;

	private IntPtr auraMonoLocalPlayerLookDecisionsFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoLocalPlayerLookInteractTargetClassPtr = IntPtr.Zero;

	private IntPtr auraMonoLocalPlayerLookTargetListFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectPriorityInfoShapeFieldPtr = IntPtr.Zero;

	private IntPtr auraMonoDynamicLevelObjectGetUniqueIdMethodPtr = IntPtr.Zero;

	private static MonoGetRootDomainDelegate auraMonoGetRootDomain;

	private static MonoThreadAttachDelegate auraMonoThreadAttach;

	private static MonoImageLoadedDelegate auraMonoImageLoaded;

	private static MonoClassFromNameDelegate auraMonoClassFromName;

	private static MonoClassGetMethodFromNameDelegate auraMonoClassGetMethodFromName;

	private static MonoClassGetFieldFromNameDelegate auraMonoClassGetFieldFromName;

	private static MonoFieldGetValueDelegate auraMonoFieldGetValue;

	private static MonoFieldGetValueObjectDelegate auraMonoFieldGetValueObject;

	private static MonoRuntimeInvokeDelegate auraMonoRuntimeInvoke;

	private static MonoObjectUnboxDelegate auraMonoObjectUnbox;

	private static MonoStringNewDelegate auraMonoStringNew;

	private static MonoStringToUtf8Delegate auraMonoStringToUtf8;

	private static MonoFreeDelegate auraMonoFree;

	private static MonoObjectGetClassDelegate auraMonoObjectGetClass;

	private static MonoClassIsValueTypeDelegate auraMonoClassIsValueType;

	private static MonoClassGetParentDelegate auraMonoClassGetParent;

	private static MonoArrayLengthDelegate auraMonoArrayLength;

	private static MonoArrayAddrWithSizeDelegate auraMonoArrayAddrWithSize;

	private static MonoArrayNewDelegate auraMonoArrayNew;

	private static MonoClassVtableDelegate auraMonoClassVtable;

	private static MonoFieldStaticGetValueDelegate auraMonoFieldStaticGetValue;

	private static MonoObjectNewDelegate auraMonoObjectNew;

	private static MonoRuntimeObjectInitDelegate auraMonoRuntimeObjectInit;

	private IntPtr auraMonoTypeGetTypeMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoActivatorCreateInstanceMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoUInt64ClassPtr = IntPtr.Zero;

	private IntPtr auraMonoArrayGetValueMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoFocusSetCountMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoFocusSetCopyToMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectedGetKeysMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectedKeysCountMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectedKeysCopyToMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoUInt64ListCountMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoUInt64ListGetItemMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoUInt64ListClearMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoCachedUInt64ListObj = IntPtr.Zero;

	private IntPtr auraMonoSelectPriorityListClassPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectPriorityListCountMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectPriorityListGetItemMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoSelectPriorityListClearMethodPtr = IntPtr.Zero;

	private IntPtr auraMonoCachedSelectPriorityListObj = IntPtr.Zero;

	private void ScanMeteorites()
	{
		meteorList = ((IEnumerable<GameObject>)Object.FindObjectsOfType<GameObject>()).Where((GameObject obj) => (Object)(object)obj != (Object)null && obj.activeInHierarchy && ((Object)obj).name.StartsWith("p_rock_meteorite")).ToList();
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

	private string GetConfigPath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "Config.xml");
	}

	private string GetKeybindsPath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "keybinds.json");
	}

	private UnifiedConfigData LoadUnifiedConfig()
	{
		try
		{
			string configPath = GetConfigPath();
			if (!File.Exists(configPath))
			{
				return null;
			}
			string text = File.ReadAllText(configPath);
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(UnifiedConfigData));
			UnifiedConfigData unifiedConfigData;
			using (StringReader textReader = new StringReader(text))
			{
				unifiedConfigData = xmlSerializer.Deserialize(textReader) as UnifiedConfigData;
			}
			if (unifiedConfigData == null)
			{
				return null;
			}
			if (unifiedConfigData.Keybinds == null)
			{
				unifiedConfigData.Keybinds = new KeybindConfigData();
			}
			if (unifiedConfigData.UiTheme == null)
			{
				unifiedConfigData.UiTheme = new UiThemeConfigData();
			}
			if (unifiedConfigData.Radar == null)
			{
				unifiedConfigData.Radar = new RadarConfigData();
			}
			if (unifiedConfigData.Patrol == null)
			{
				unifiedConfigData.Patrol = new PatrolData();
			}
			if (unifiedConfigData.Patrol.Points == null)
			{
				unifiedConfigData.Patrol.Points = new List<SerializableVector3>();
			}
			if (unifiedConfigData.TreeFarmPatrol == null)
			{
				unifiedConfigData.TreeFarmPatrol = new TreeFarmPatrolData();
			}
			if (unifiedConfigData.TreeFarmPatrol.Points == null)
			{
				unifiedConfigData.TreeFarmPatrol.Points = new List<TreeFarmPatrolPoint>();
			}
			if (unifiedConfigData.CookingPatrolSaves == null)
			{
				unifiedConfigData.CookingPatrolSaves = new List<NamedCookingPatrolSave>();
			}
			foreach (NamedCookingPatrolSave cookingPatrolSafe in unifiedConfigData.CookingPatrolSaves)
			{
				if (cookingPatrolSafe != null && cookingPatrolSafe.Points == null)
				{
					cookingPatrolSafe.Points = new List<CookingPatrolPoint>();
				}
			}
			if (unifiedConfigData.CustomTeleports == null)
			{
				unifiedConfigData.CustomTeleports = new List<CustomTeleportEntry>();
			}
			return unifiedConfigData;
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error loading unified config: " + ex.Message);
			return null;
		}
	}

	private UnifiedConfigData LoadOrCreateUnifiedConfig()
	{
		return LoadUnifiedConfig() ?? new UnifiedConfigData();
	}

	private void SaveUnifiedConfig(UnifiedConfigData data)
	{
		if (data == null)
		{
			data = new UnifiedConfigData();
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(UnifiedConfigData));
		using StringWriter stringWriter = new StringWriter();
		xmlSerializer.Serialize(stringWriter, data);
		File.WriteAllText(GetConfigPath(), stringWriter.ToString());
	}

	private void PopulateKeybindConfig(KeybindConfigData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected I4, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected I4, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected I4, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected I4, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected I4, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected I4, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected I4, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected I4, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected I4, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected I4, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected I4, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected I4, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected I4, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected I4, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected I4, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected I4, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected I4, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected I4, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected I4, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected I4, but got Unknown
		data.keyToggleMenu = (int)keyToggleMenu;
		data.keyToggleRadar = (int)keyToggleRadar;
		data.keyAutoForaging = (int)keyAutoForaging;
		data.keyAuraFarm = (int)keyAuraFarm;
		data.keyAutoFish = (int)keyAutoFish;
		data.keyAutoFishingTeleport = (int)keyAutoFishingTeleport;
		data.keyAutoCook = (int)keyAutoCook;
		data.keyBypassUI = (int)keyBypassUI;
		data.keyDisableAll = (int)keyDisableAll;
		data.keyInspectPlayer = (int)keyInspectPlayer;
		data.keyInspectMove = (int)keyInspectMove;
		data.keyAutoRepair = (int)keyAutoRepair;
		data.keyAutoJoinFriend = (int)keyAutoJoinFriend;
		data.keyJoinPublic = (int)keyJoinPublic;
		data.keyJoinMyTown = (int)keyJoinMyTown;
		data.keyNoclip = (int)keyNoclip;
		data.keyAutoEat = (int)keyAutoEat;
		data.keyAntiAfk = (int)keyAntiAfk;
		data.keyBypassOverlap = (int)keyBypassOverlap;
		data.keyBirdVacuum = (int)keyBirdVacuum;
		data.keyAutoSnow = (int)autoSnowHotkey;
		data.keyGameSpeed1x = (int)keyGameSpeed1x;
		data.keyGameSpeed2x = (int)keyGameSpeed2x;
		data.keyGameSpeed5x = (int)keyGameSpeed5x;
		data.keyGameSpeed10x = (int)keyGameSpeed10x;
		data.keyEquipAxe = (int)keyEquipAxe;
		data.keyEquipNet = (int)keyEquipNet;
		data.keyEquipRod = (int)keyEquipRod;
		data.noclipSpeed = noclipSpeed;
		data.noclipBoostMultiplier = noclipBoostMultiplier;
		data.areaLoadDelay = areaLoadDelay;
		data.resourceTeleportCooldown = resourceTeleportCooldown;
		data.resourceClickDuration = resourceClickDuration;
		data.resourceAutoRepairPauseSeconds = resourceAutoRepairPauseSeconds;
		data.gameSpeed = gameSpeed;
		data.customCameraFOVEnabled = customCameraFOVEnabled;
		data.cameraFOV = cameraFOV;
		data.snowClickInterval = snowClickInterval;
		data.sculptIconClickInterval = sculptIconClickInterval;
		data.cookingAutoSpeed = cookingAutoSpeed;
		data.cookingWaitAtSpot = cookingWaitAtSpot;
		data.autoFishScanTimeout = autoFishFarm?.scanTimeout ?? (-1f);
		data.autoFishTeleportDelay = autoFishFarm?.teleportDelay ?? (-1f);
		data.autoFishFishShadowDetectRange = autoFishLogic?.fishShadowDetectRange ?? (-1f);
		data.autoFishReelMaxDuration = autoFishLogic?.reelMaxDuration ?? (-1f);
		data.autoFishReelHoldDuration = autoFishLogic?.reelHoldDuration ?? (-1f);
		data.autoFishReelPauseDuration = autoFishLogic?.reelPauseDuration ?? (-1f);
		data.insectCatchCooldown = InsectFarm.GetCatchCooldown();
		data.insectScanRange = InsectFarm.GetScanRange();
		data.insectBatchSize = InsectFarm.GetBatchSize();
		data.notificationsEnabled = notificationsEnabled;
		data.blockGameUiWhenMenuOpen = blockGameUiWhenMenuOpen;
		data.autoClickStartEnabled = autoClickStartEnabled;
		data.maxAutoEatAttempts = maxAutoEatAttempts;
		data.showStatusOverlay = showStatusOverlay;
		data.hideIdEnabled = hideIdEnabled;
		data.antiAfkEnabled = antiAfkEnabled;
		data.antiAfkInterval = antiAfkInterval;
		data.autoRepairType = autoRepairType;
		data.autoEatFoodType = autoEatFoodType;
		data.repairTeleportBackEnabled = repairTeleportBackEnabled;
		data.collectEventResources = collectEventResources;
	}

	private void ApplyKeybindConfig(KeybindConfigData data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			keyToggleMenu = (KeyCode)data.keyToggleMenu;
			keyToggleRadar = (KeyCode)data.keyToggleRadar;
			keyAutoForaging = (KeyCode)data.keyAutoForaging;
			keyAuraFarm = (KeyCode)data.keyAuraFarm;
			keyAutoFish = (KeyCode)data.keyAutoFish;
			keyAutoFishingTeleport = (KeyCode)data.keyAutoFishingTeleport;
			keyAutoCook = (KeyCode)data.keyAutoCook;
			keyBypassUI = (KeyCode)data.keyBypassUI;
			keyDisableAll = (KeyCode)data.keyDisableAll;
			keyInspectPlayer = (KeyCode)data.keyInspectPlayer;
			keyInspectMove = (KeyCode)data.keyInspectMove;
			keyAutoRepair = (KeyCode)data.keyAutoRepair;
			keyAutoJoinFriend = (KeyCode)data.keyAutoJoinFriend;
			keyJoinPublic = (KeyCode)data.keyJoinPublic;
			keyJoinMyTown = (KeyCode)data.keyJoinMyTown;
			keyNoclip = (KeyCode)data.keyNoclip;
			keyAutoEat = (KeyCode)data.keyAutoEat;
			keyAntiAfk = (KeyCode)data.keyAntiAfk;
			keyBypassOverlap = (KeyCode)data.keyBypassOverlap;
			keyBirdVacuum = (KeyCode)data.keyBirdVacuum;
			autoSnowHotkey = (KeyCode)data.keyAutoSnow;
			keyGameSpeed1x = (KeyCode)data.keyGameSpeed1x;
			keyGameSpeed2x = (KeyCode)data.keyGameSpeed2x;
			keyGameSpeed5x = (KeyCode)data.keyGameSpeed5x;
			keyGameSpeed10x = (KeyCode)data.keyGameSpeed10x;
			keyEquipAxe = (KeyCode)data.keyEquipAxe;
			keyEquipNet = (KeyCode)data.keyEquipNet;
			keyEquipRod = (KeyCode)data.keyEquipRod;
			noclipSpeed = data.noclipSpeed;
			noclipBoostMultiplier = data.noclipBoostMultiplier;
			areaLoadDelay = data.areaLoadDelay;
			resourceTeleportCooldown = data.resourceTeleportCooldown;
			resourceClickDuration = data.resourceClickDuration;
			resourceAutoRepairPauseSeconds = data.resourceAutoRepairPauseSeconds;
			gameSpeed = data.gameSpeed;
			customCameraFOVEnabled = data.customCameraFOVEnabled;
			cameraFOV = data.cameraFOV;
			snowClickInterval = data.snowClickInterval;
			sculptIconClickInterval = data.sculptIconClickInterval;
			cookingAutoSpeed = data.cookingAutoSpeed;
			cookingWaitAtSpot = data.cookingWaitAtSpot;
			saved_autoFishScanTimeout = data.autoFishScanTimeout;
			saved_autoFishTeleportDelay = data.autoFishTeleportDelay;
			saved_autoFishFishShadowDetectRange = data.autoFishFishShadowDetectRange;
			saved_autoFishReelMaxDuration = data.autoFishReelMaxDuration;
			saved_autoFishReelHoldDuration = data.autoFishReelHoldDuration;
			saved_autoFishReelPauseDuration = data.autoFishReelPauseDuration;
			if (data.insectCatchCooldown > 0f)
			{
				InsectFarm.SetCatchCooldown(data.insectCatchCooldown);
			}
			if (data.insectScanRange > 0f)
			{
				InsectFarm.SetScanRange(data.insectScanRange);
			}
			if (data.insectBatchSize > 0)
			{
				InsectFarm.SetBatchSize(data.insectBatchSize);
			}
			notificationsEnabled = data.notificationsEnabled;
			blockGameUiWhenMenuOpen = data.blockGameUiWhenMenuOpen;
			autoClickStartEnabled = data.autoClickStartEnabled;
			maxAutoEatAttempts = data.maxAutoEatAttempts;
			showStatusOverlay = data.showStatusOverlay;
			hideIdEnabled = data.hideIdEnabled;
			antiAfkEnabled = data.antiAfkEnabled;
			antiAfkInterval = Mathf.Clamp(data.antiAfkInterval, 5f, 120f);
			autoRepairType = Mathf.Clamp(data.autoRepairType, 0, autoRepairOptions.Length - 1);
			autoEatFoodType = Mathf.Clamp(data.autoEatFoodType, 0, autoEatFoodOptions.Length - 1);
			repairTeleportBackEnabled = data.repairTeleportBackEnabled;
			collectEventResources = data.collectEventResources;
		}
	}

	private void PopulateUiThemeConfig(UiThemeConfigData data)
	{
		data.uiAccentR = uiAccentR;
		data.uiAccentG = uiAccentG;
		data.uiAccentB = uiAccentB;
		data.uiTextR = uiTextR;
		data.uiTextG = uiTextG;
		data.uiTextB = uiTextB;
		data.uiMainTabTextR = uiMainTabTextR;
		data.uiMainTabTextG = uiMainTabTextG;
		data.uiMainTabTextB = uiMainTabTextB;
		data.uiSubTabTextR = uiSubTabTextR;
		data.uiSubTabTextG = uiSubTabTextG;
		data.uiSubTabTextB = uiSubTabTextB;
		data.uiWindowR = uiWindowR;
		data.uiWindowG = uiWindowG;
		data.uiWindowB = uiWindowB;
		data.uiPanelR = uiPanelR;
		data.uiPanelG = uiPanelG;
		data.uiPanelB = uiPanelB;
		data.uiContentR = uiContentR;
		data.uiContentG = uiContentG;
		data.uiContentB = uiContentB;
		data.uiWindowAlpha = uiWindowAlpha;
		data.uiPanelAlpha = uiPanelAlpha;
		data.uiContentAlpha = uiContentAlpha;
	}

	private void ApplyUiThemeConfig(UiThemeConfigData data)
	{
		if (data != null)
		{
			uiAccentR = Mathf.Clamp01(data.uiAccentR);
			uiAccentG = Mathf.Clamp01(data.uiAccentG);
			uiAccentB = Mathf.Clamp01(data.uiAccentB);
			uiTextR = Mathf.Clamp01(data.uiTextR);
			uiTextG = Mathf.Clamp01(data.uiTextG);
			uiTextB = Mathf.Clamp01(data.uiTextB);
			uiMainTabTextR = Mathf.Clamp01(data.uiMainTabTextR);
			uiMainTabTextG = Mathf.Clamp01(data.uiMainTabTextG);
			uiMainTabTextB = Mathf.Clamp01(data.uiMainTabTextB);
			uiSubTabTextR = Mathf.Clamp01(data.uiSubTabTextR);
			uiSubTabTextG = Mathf.Clamp01(data.uiSubTabTextG);
			uiSubTabTextB = Mathf.Clamp01(data.uiSubTabTextB);
			uiWindowR = Mathf.Clamp01(data.uiWindowR);
			uiWindowG = Mathf.Clamp01(data.uiWindowG);
			uiWindowB = Mathf.Clamp01(data.uiWindowB);
			uiPanelR = Mathf.Clamp01(data.uiPanelR);
			uiPanelG = Mathf.Clamp01(data.uiPanelG);
			uiPanelB = Mathf.Clamp01(data.uiPanelB);
			uiContentR = Mathf.Clamp01(data.uiContentR);
			uiContentG = Mathf.Clamp01(data.uiContentG);
			uiContentB = Mathf.Clamp01(data.uiContentB);
			uiWindowAlpha = Mathf.Clamp(data.uiWindowAlpha, 0.15f, 1f);
			uiPanelAlpha = Mathf.Clamp(data.uiPanelAlpha, 0.15f, 1f);
			uiContentAlpha = Mathf.Clamp(data.uiContentAlpha, 0.15f, 1f);
		}
	}

	private void PopulateRadarConfig(RadarConfigData data)
	{
		data.radarMarkerStyle = radarMarkerStyle;
		data.priorityFiddlehead = priorityFiddlehead;
		data.priorityTallMustard = priorityTallMustard;
		data.priorityBurdock = priorityBurdock;
		data.priorityMustardGreens = priorityMustardGreens;
	}

	private void ApplyRadarConfig(RadarConfigData data)
	{
		if (data != null)
		{
			radarMarkerStyle = data.radarMarkerStyle;
			priorityFiddlehead = data.priorityFiddlehead;
			priorityTallMustard = data.priorityTallMustard;
			priorityBurdock = data.priorityBurdock;
			priorityMustardGreens = data.priorityMustardGreens;
		}
	}

	private void PopulateAllConfigSections(UnifiedConfigData data)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		PopulateKeybindConfig(data.Keybinds);
		PopulateUiThemeConfig(data.UiTheme);
		PopulateRadarConfig(data.Radar);
		data.Patrol = new PatrolData();
		foreach (Vector3 patrolPoint in patrolPoints)
		{
			data.Patrol.Points.Add(new SerializableVector3(patrolPoint));
		}
		data.TreeFarmPatrol = new TreeFarmPatrolData();
		data.TreeFarmPatrol.Points = new List<TreeFarmPatrolPoint>(treeFarmPoints);
		if (data.CookingPatrolSaves == null)
		{
			data.CookingPatrolSaves = new List<NamedCookingPatrolSave>();
		}
		string currentCookingName = SanitizeCookingPatrolSaveName(cookingPatrolSaveName);
		if (!string.IsNullOrEmpty(currentCookingName))
		{
			data.CookingPatrolSaves.RemoveAll((NamedCookingPatrolSave s) => string.Equals(SanitizeCookingPatrolSaveName(s?.Name), currentCookingName, StringComparison.OrdinalIgnoreCase));
			data.CookingPatrolSaves.Add(new NamedCookingPatrolSave
			{
				Name = currentCookingName,
				Points = new List<CookingPatrolPoint>(cookingPatrolPoints)
			});
		}
		data.CustomTeleports = new List<CustomTeleportEntry>();
		foreach (CustomTeleportEntry customTeleport in customTeleportList)
		{
			if (customTeleport != null)
			{
				data.CustomTeleports.Add(new CustomTeleportEntry
				{
					name = (customTeleport.name ?? "").Replace("\"", "").Replace("\\", ""),
					position = customTeleport.position
				});
			}
		}
	}

	private void SaveKeybinds(bool showNotification = true)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg("Keybinds Saved!");
			if (showNotification)
			{
				AddMenuNotification("Keybinds saved", new Color(0.55f, 0.88f, 1f));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Saving Keybinds: " + ex.Message);
			AddMenuNotification("Failed to save keybinds", new Color(1f, 0.4f, 0.4f));
		}
	}

	private void LoadKeybinds()
	{
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				ApplyKeybindConfig(unifiedConfigData.Keybinds);
				MelonLogger.Msg("Keybinds Loaded.");
				AddMenuNotification("Keybinds loaded", new Color(0.55f, 0.88f, 1f));
				return;
			}
			string keybindsPath = GetKeybindsPath();
			if (!File.Exists(keybindsPath))
			{
				return;
			}
			string[] array = File.ReadAllLines(keybindsPath);
			foreach (string text in array)
			{
				if (text.Contains("keyToggleMenu"))
				{
					keyToggleMenu = (KeyCode)GetJsonInt(text, "\"keyToggleMenu\":");
				}
				else if (text.Contains("keyToggleRadar"))
				{
					keyToggleRadar = (KeyCode)GetJsonInt(text, "\"keyToggleRadar\":");
				}
				else if (text.Contains("keyAutoFarm") || text.Contains("keyAutoForaging"))
				{
					keyAutoForaging = (KeyCode)GetJsonInt(text, text.Contains("keyAutoFarm") ? "\"keyAutoFarm\":" : "\"keyAutoForaging\":");
				}
				else if (text.Contains("keyAuraFarm"))
				{
					keyAuraFarm = (KeyCode)GetJsonInt(text, "\"keyAuraFarm\":");
				}
				else if (text.Contains("keyAutoFishFarm") || text.Contains("keyAutoFishingTeleport"))
				{
					keyAutoFishingTeleport = (KeyCode)GetJsonInt(text, text.Contains("keyAutoFishFarm") ? "\"keyAutoFishFarm\":" : "\"keyAutoFishingTeleport\":");
				}
				else if (text.Contains("keyAutoFish"))
				{
					keyAutoFish = (KeyCode)GetJsonInt(text, "\"keyAutoFish\":");
				}
				else if (text.Contains("keyAutoCook"))
				{
					keyAutoCook = (KeyCode)GetJsonInt(text, "\"keyAutoCook\":");
				}
				else if (text.Contains("keyBypassUI"))
				{
					keyBypassUI = (KeyCode)GetJsonInt(text, "\"keyBypassUI\":");
				}
				else if (text.Contains("keyDisableAll"))
				{
					keyDisableAll = (KeyCode)GetJsonInt(text, "\"keyDisableAll\":");
				}
				else if (text.Contains("keyInspectPlayer"))
				{
					keyInspectPlayer = (KeyCode)GetJsonInt(text, "\"keyInspectPlayer\":");
				}
				else if (text.Contains("keyInspectMove"))
				{
					keyInspectMove = (KeyCode)GetJsonInt(text, "\"keyInspectMove\":");
				}
				else if (text.Contains("keyAutoRepair"))
				{
					keyAutoRepair = (KeyCode)GetJsonInt(text, "\"keyAutoRepair\":");
				}
				else if (text.Contains("keyAutoJoinFriend"))
				{
					keyAutoJoinFriend = (KeyCode)GetJsonInt(text, "\"keyAutoJoinFriend\":");
				}
				else if (text.Contains("keyAutoSnow"))
				{
					autoSnowHotkey = (KeyCode)GetJsonInt(text, "\"keyAutoSnow\":");
				}
				else if (text.Contains("keyJoinPublic"))
				{
					keyJoinPublic = (KeyCode)GetJsonInt(text, "\"keyJoinPublic\":");
				}
				else if (text.Contains("keyJoinMyTown"))
				{
					keyJoinMyTown = (KeyCode)GetJsonInt(text, "\"keyJoinMyTown\":");
				}
				else if (text.Contains("keyNoclip"))
				{
					keyNoclip = (KeyCode)GetJsonInt(text, "\"keyNoclip\":");
				}
				else if (text.Contains("noclipSpeed"))
				{
					noclipSpeed = GetJsonFloat(text, "\"noclipSpeed\":");
				}
				else if (text.Contains("noclipBoostMultiplier"))
				{
					noclipBoostMultiplier = GetJsonFloat(text, "\"noclipBoostMultiplier\":");
				}
				else if (text.Contains("areaLoadDelay"))
				{
					areaLoadDelay = GetJsonInt(text, "\"areaLoadDelay\":");
				}
				else if (text.Contains("resourceTeleportCooldown"))
				{
					resourceTeleportCooldown = GetJsonFloat(text, "\"resourceTeleportCooldown\":");
				}
				else if (text.Contains("resourceClickDuration"))
				{
					resourceClickDuration = GetJsonFloat(text, "\"resourceClickDuration\":");
				}
				else if (text.Contains("resourceAutoRepairPauseSeconds"))
				{
					resourceAutoRepairPauseSeconds = GetJsonFloat(text, "\"resourceAutoRepairPauseSeconds\":");
				}
				else if (text.Contains("gameSpeed"))
				{
					gameSpeed = GetJsonFloat(text, "\"gameSpeed\":");
				}
				else if (text.Contains("customCameraFOVEnabled"))
				{
					customCameraFOVEnabled = GetJsonInt(text, "\"customCameraFOVEnabled\":") != 0;
				}
				else if (text.Contains("cameraFOV"))
				{
					cameraFOV = GetJsonFloat(text, "\"cameraFOV\":");
				}
				else if (text.Contains("snowClickInterval"))
				{
					snowClickInterval = GetJsonFloat(text, "\"snowClickInterval\":");
				}
				else if (text.Contains("sculptIconClickInterval"))
				{
					sculptIconClickInterval = GetJsonFloat(text, "\"sculptIconClickInterval\":");
				}
				else if (text.Contains("cookingAutoSpeed"))
				{
					cookingAutoSpeed = GetJsonFloat(text, "\"cookingAutoSpeed\":");
				}
				else if (text.Contains("cookingWaitAtSpot"))
				{
					cookingWaitAtSpot = GetJsonFloat(text, "\"cookingWaitAtSpot\":");
				}
				else if (text.Contains("autoFishScanTimeout"))
				{
					saved_autoFishScanTimeout = GetJsonFloat(text, "\"autoFishScanTimeout\":");
				}
				else if (text.Contains("autoFishTeleportDelay"))
				{
					saved_autoFishTeleportDelay = GetJsonFloat(text, "\"autoFishTeleportDelay\":");
				}
				else if (text.Contains("autoFishFishShadowDetectRange"))
				{
					saved_autoFishFishShadowDetectRange = GetJsonFloat(text, "\"autoFishFishShadowDetectRange\":");
				}
				else if (text.Contains("autoFishReelMaxDuration"))
				{
					saved_autoFishReelMaxDuration = GetJsonFloat(text, "\"autoFishReelMaxDuration\":");
				}
				else if (text.Contains("autoFishReelHoldDuration"))
				{
					saved_autoFishReelHoldDuration = GetJsonFloat(text, "\"autoFishReelHoldDuration\":");
				}
				else if (text.Contains("autoFishReelPauseDuration"))
				{
					saved_autoFishReelPauseDuration = GetJsonFloat(text, "\"autoFishReelPauseDuration\":");
				}
				else if (text.Contains("insectCatchCooldown"))
				{
					InsectFarm.SetCatchCooldown(GetJsonFloat(text, "\"insectCatchCooldown\":"));
				}
				else if (text.Contains("insectScanRange"))
				{
					InsectFarm.SetScanRange(GetJsonFloat(text, "\"insectScanRange\":"));
				}
				else if (text.Contains("insectBatchSize"))
				{
					InsectFarm.SetBatchSize(GetJsonInt(text, "\"insectBatchSize\":"));
				}
				else if (text.Contains("insectTeleportCooldown"))
				{
					InsectFarm.SetCatchCooldown(GetJsonFloat(text, "\"insectTeleportCooldown\":"));
				}
				else if (text.Contains("insectScanTimeout"))
				{
					InsectFarm.SetScanRange(GetJsonFloat(text, "\"insectScanTimeout\":"));
				}
				else if (text.Contains("keyAutoEat"))
				{
					keyAutoEat = (KeyCode)GetJsonInt(text, "\"keyAutoEat\":");
				}
				else if (text.Contains("keyAntiAfk"))
				{
					keyAntiAfk = (KeyCode)GetJsonInt(text, "\"keyAntiAfk\":");
				}
				else if (text.Contains("keyBypassOverlap"))
				{
					keyBypassOverlap = (KeyCode)GetJsonInt(text, "\"keyBypassOverlap\":");
				}
				else if (text.Contains("keyBirdVacuum"))
				{
					keyBirdVacuum = (KeyCode)GetJsonInt(text, "\"keyBirdVacuum\":");
				}
				else if (text.Contains("notificationsEnabled"))
				{
					notificationsEnabled = GetJsonInt(text, "\"notificationsEnabled\":") != 0;
				}
				else if (text.Contains("blockGameUiWhenMenuOpen"))
				{
					blockGameUiWhenMenuOpen = GetJsonInt(text, "\"blockGameUiWhenMenuOpen\":") != 0;
				}
				else if (text.Contains("showStatusOverlay"))
				{
					showStatusOverlay = GetJsonInt(text, "\"showStatusOverlay\":") != 0;
				}
				else if (text.Contains("maxAutoEatAttempts"))
				{
					maxAutoEatAttempts = GetJsonInt(text, "\"maxAutoEatAttempts\":");
				}
				else if (text.Contains("autoClickStartEnabled"))
				{
					autoClickStartEnabled = GetJsonInt(text, "\"autoClickStartEnabled\":") != 0;
				}
				else if (text.Contains("hideIdEnabled"))
				{
					hideIdEnabled = GetJsonInt(text, "\"hideIdEnabled\":") != 0;
				}
				else if (text.Contains("antiAfkEnabled"))
				{
					antiAfkEnabled = GetJsonInt(text, "\"antiAfkEnabled\":") != 0;
				}
				else if (text.Contains("antiAfkInterval"))
				{
					antiAfkInterval = Mathf.Clamp(GetJsonFloat(text, "\"antiAfkInterval\":"), 5f, 120f);
				}
				else if (text.Contains("autoRepairType"))
				{
					autoRepairType = Mathf.Clamp(GetJsonInt(text, "\"autoRepairType\":"), 0, autoRepairOptions.Length - 1);
				}
				else if (text.Contains("autoEatFoodType"))
				{
					autoEatFoodType = Mathf.Clamp(GetJsonInt(text, "\"autoEatFoodType\":"), 0, autoEatFoodOptions.Length - 1);
				}
				else if (text.Contains("repairTeleportBackEnabled"))
				{
					repairTeleportBackEnabled = GetJsonInt(text, "\"repairTeleportBackEnabled\":") != 0;
				}
				else if (text.Contains("collectEventResources"))
				{
					collectEventResources = GetJsonInt(text, "\"collectEventResources\":") != 0;
				}
				else if (text.Contains("collectFiddlehead"))
				{
					collectEventResources = collectEventResources || GetJsonInt(text, "\"collectFiddlehead\":") != 0;
				}
				else if (text.Contains("collectTallMustard"))
				{
					collectEventResources = collectEventResources || GetJsonInt(text, "\"collectTallMustard\":") != 0;
				}
				else if (text.Contains("collectBurdock"))
				{
					collectEventResources = collectEventResources || GetJsonInt(text, "\"collectBurdock\":") != 0;
				}
				else if (text.Contains("collectMustardGreens"))
				{
					collectEventResources = collectEventResources || GetJsonInt(text, "\"collectMustardGreens\":") != 0;
				}
			}
			MelonLogger.Msg("Keybinds Loaded.");
			AddMenuNotification("Keybinds loaded", new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Loading Keybinds: " + ex.Message);
			AddMenuNotification("Failed to load keybinds", new Color(1f, 0.4f, 0.4f));
		}
	}

	private int GetJsonInt(string line, string key)
	{
		int num = line.IndexOf(key);
		if (num == -1)
		{
			return 0;
		}
		for (num += key.Length; num < line.Length && (line[num] == ' ' || line[num] == ':'); num++)
		{
		}
		int i;
		for (i = num; i < line.Length && line[i] != ',' && line[i] != '}'; i++)
		{
		}
		if (int.TryParse(line.Substring(num, i - num).Trim(), out var result))
		{
			return result;
		}
		return 0;
	}

	private void InvalidateThemeCache()
	{
		themeInitialized = false;
		themeWindowStyle = null;
		themePanelStyle = null;
		themeContentStyle = null;
		themeSidebarButtonStyle = null;
		themeSidebarButtonActiveStyle = null;
		themePrimaryButtonStyle = null;
		themeDangerButtonStyle = null;
		themeTopTabStyle = null;
		themeTopTabActiveStyle = null;
		uiCircleTexture = null;
		uiHueTexture = null;
		uiSvTexture = null;
		uiPickerHueCached = -1f;
		if (themeTextures.Count <= 0)
		{
			return;
		}
		foreach (Texture2D themeTexture in themeTextures)
		{
			if ((Object)(object)themeTexture != (Object)null)
			{
				Object.Destroy((Object)(object)themeTexture);
			}
		}
		themeTextures.Clear();
	}

	private string GetUiThemePath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "ui_theme.json");
	}

	private void SaveUiTheme()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg("UI Theme Saved.");
			AddMenuNotification("UI theme saved", new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Saving UI Theme: " + ex.Message);
			AddMenuNotification("Failed to save UI theme", new Color(1f, 0.4f, 0.4f));
		}
	}

	private void LoadUiTheme()
	{
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				ApplyUiThemeConfig(unifiedConfigData.UiTheme);
				InvalidateThemeCache();
				uiThemeHexInput = ColorToHex(GetUiThemeColorTargetValue(uiThemeColorTarget));
				MelonLogger.Msg("UI Theme Loaded.");
				AddMenuNotification("UI theme loaded", new Color(0.55f, 0.88f, 1f));
				return;
			}
			string uiThemePath = GetUiThemePath();
			if (!File.Exists(uiThemePath))
			{
				return;
			}
			string[] array = File.ReadAllLines(uiThemePath);
			foreach (string text in array)
			{
				if (text.Contains("uiAccentR"))
				{
					uiAccentR = GetJsonFloat(text, "\"uiAccentR\":");
				}
				else if (text.Contains("uiAccentG"))
				{
					uiAccentG = GetJsonFloat(text, "\"uiAccentG\":");
				}
				else if (text.Contains("uiAccentB"))
				{
					uiAccentB = GetJsonFloat(text, "\"uiAccentB\":");
				}
				else if (text.Contains("uiTextR"))
				{
					uiTextR = GetJsonFloat(text, "\"uiTextR\":");
				}
				else if (text.Contains("uiTextG"))
				{
					uiTextG = GetJsonFloat(text, "\"uiTextG\":");
				}
				else if (text.Contains("uiTextB"))
				{
					uiTextB = GetJsonFloat(text, "\"uiTextB\":");
				}
				else if (text.Contains("uiMainTabTextR"))
				{
					uiMainTabTextR = GetJsonFloat(text, "\"uiMainTabTextR\":");
				}
				else if (text.Contains("uiMainTabTextG"))
				{
					uiMainTabTextG = GetJsonFloat(text, "\"uiMainTabTextG\":");
				}
				else if (text.Contains("uiMainTabTextB"))
				{
					uiMainTabTextB = GetJsonFloat(text, "\"uiMainTabTextB\":");
				}
				else if (text.Contains("uiSubTabTextR"))
				{
					uiSubTabTextR = GetJsonFloat(text, "\"uiSubTabTextR\":");
				}
				else if (text.Contains("uiSubTabTextG"))
				{
					uiSubTabTextG = GetJsonFloat(text, "\"uiSubTabTextG\":");
				}
				else if (text.Contains("uiSubTabTextB"))
				{
					uiSubTabTextB = GetJsonFloat(text, "\"uiSubTabTextB\":");
				}
				else if (text.Contains("uiWindowR"))
				{
					uiWindowR = GetJsonFloat(text, "\"uiWindowR\":");
				}
				else if (text.Contains("uiWindowG"))
				{
					uiWindowG = GetJsonFloat(text, "\"uiWindowG\":");
				}
				else if (text.Contains("uiWindowB"))
				{
					uiWindowB = GetJsonFloat(text, "\"uiWindowB\":");
				}
				else if (text.Contains("uiPanelR"))
				{
					uiPanelR = GetJsonFloat(text, "\"uiPanelR\":");
				}
				else if (text.Contains("uiPanelG"))
				{
					uiPanelG = GetJsonFloat(text, "\"uiPanelG\":");
				}
				else if (text.Contains("uiPanelB"))
				{
					uiPanelB = GetJsonFloat(text, "\"uiPanelB\":");
				}
				else if (text.Contains("uiContentR"))
				{
					uiContentR = GetJsonFloat(text, "\"uiContentR\":");
				}
				else if (text.Contains("uiContentG"))
				{
					uiContentG = GetJsonFloat(text, "\"uiContentG\":");
				}
				else if (text.Contains("uiContentB"))
				{
					uiContentB = GetJsonFloat(text, "\"uiContentB\":");
				}
				else if (text.Contains("uiWindowAlpha"))
				{
					uiWindowAlpha = GetJsonFloat(text, "\"uiWindowAlpha\":");
				}
				else if (text.Contains("uiPanelAlpha"))
				{
					uiPanelAlpha = GetJsonFloat(text, "\"uiPanelAlpha\":");
				}
				else if (text.Contains("uiContentAlpha"))
				{
					uiContentAlpha = GetJsonFloat(text, "\"uiContentAlpha\":");
				}
			}
			uiAccentR = Mathf.Clamp01(uiAccentR);
			uiAccentG = Mathf.Clamp01(uiAccentG);
			uiAccentB = Mathf.Clamp01(uiAccentB);
			uiTextR = Mathf.Clamp01(uiTextR);
			uiTextG = Mathf.Clamp01(uiTextG);
			uiTextB = Mathf.Clamp01(uiTextB);
			uiMainTabTextR = Mathf.Clamp01(uiMainTabTextR);
			uiMainTabTextG = Mathf.Clamp01(uiMainTabTextG);
			uiMainTabTextB = Mathf.Clamp01(uiMainTabTextB);
			uiSubTabTextR = Mathf.Clamp01(uiSubTabTextR);
			uiSubTabTextG = Mathf.Clamp01(uiSubTabTextG);
			uiSubTabTextB = Mathf.Clamp01(uiSubTabTextB);
			uiWindowR = Mathf.Clamp01(uiWindowR);
			uiWindowG = Mathf.Clamp01(uiWindowG);
			uiWindowB = Mathf.Clamp01(uiWindowB);
			uiPanelR = Mathf.Clamp01(uiPanelR);
			uiPanelG = Mathf.Clamp01(uiPanelG);
			uiPanelB = Mathf.Clamp01(uiPanelB);
			uiContentR = Mathf.Clamp01(uiContentR);
			uiContentG = Mathf.Clamp01(uiContentG);
			uiContentB = Mathf.Clamp01(uiContentB);
			uiWindowAlpha = Mathf.Clamp(uiWindowAlpha, 0.15f, 1f);
			uiPanelAlpha = Mathf.Clamp(uiPanelAlpha, 0.15f, 1f);
			uiContentAlpha = Mathf.Clamp(uiContentAlpha, 0.15f, 1f);
			InvalidateThemeCache();
			uiThemeHexInput = ColorToHex(GetUiThemeColorTargetValue(uiThemeColorTarget));
			MelonLogger.Msg("UI Theme Loaded.");
			AddMenuNotification("UI theme loaded", new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Loading UI Theme: " + ex.Message);
			AddMenuNotification("Failed to load UI theme", new Color(1f, 0.4f, 0.4f));
		}
	}

	private string GetRadarSettingsPath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "radar_settings.json");
	}

	private void SaveRadarSettings()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg("Radar settings saved.");
			AddMenuNotification("Radar settings saved", new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Saving Radar Settings: " + ex.Message);
			AddMenuNotification("Failed to save radar settings", new Color(1f, 0.4f, 0.4f));
		}
	}

	private void LoadRadarSettings()
	{
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				ApplyRadarConfig(unifiedConfigData.Radar);
				MelonLogger.Msg("Radar settings loaded.");
				return;
			}
			string radarSettingsPath = GetRadarSettingsPath();
			if (!File.Exists(radarSettingsPath))
			{
				return;
			}
			string[] array = File.ReadAllLines(radarSettingsPath);
			foreach (string text in array)
			{
				if (text.Contains("radarMarkerStyle"))
				{
					int num = (int)GetJsonFloat(text, "\"radarMarkerStyle\":");
					radarMarkerStyle = num;
				}
				else if (text.Contains("priorityFiddlehead"))
				{
					priorityFiddlehead = GetJsonFloat(text, "\"priorityFiddlehead\":") != 0f;
				}
				else if (text.Contains("priorityTallMustard"))
				{
					priorityTallMustard = GetJsonFloat(text, "\"priorityTallMustard\":") != 0f;
				}
				else if (text.Contains("priorityBurdock"))
				{
					priorityBurdock = GetJsonFloat(text, "\"priorityBurdock\":") != 0f;
				}
				else if (text.Contains("priorityMustardGreens"))
				{
					priorityMustardGreens = GetJsonFloat(text, "\"priorityMustardGreens\":") != 0f;
				}
			}
			MelonLogger.Msg("Radar settings loaded.");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Loading Radar Settings: " + ex.Message);
		}
	}

	public override void OnInitializeMelon()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Expected O, but got Unknown
		Instance = this;
		harmonyInstance = new Harmony("com.heartopia.teleport");
		MelonLogger.Msg("Heartopia Helper initialized!");
		LoadCustomTeleports();
		LoadKeybinds();
		LoadUiTheme();
		LoadPatrolPoints();
		LoadRadarSettings();
		MelonLogger.Msg("=== Attempting Harmony Patches ===");
		try
		{
			MethodInfo method = typeof(CharacterController).GetMethod("Move", new Type[1] { typeof(Vector3) });
			MethodInfo method2 = typeof(CharacterControllerPatch).GetMethod("MovePrefix");
			if (method != null && method2 != null)
			{
				harmonyInstance.Patch((MethodBase)method, new HarmonyMethod(method2), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("✓ Successfully patched CharacterController.Move!");
			}
			else
			{
				MelonLogger.Msg($"✗ Failed to find methods - ccMove: {method != null}, prefix: {method2 != null}");
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("✗ CharacterController.Move patch failed: " + ex.Message);
		}
		try
		{
			MethodInfo setMethod = typeof(Transform).GetProperty("position").GetSetMethod();
			MethodInfo method3 = typeof(TransformPositionPatch).GetMethod("SetPositionPrefix");
			if (setMethod != null && method3 != null)
			{
				harmonyInstance.Patch((MethodBase)setMethod, new HarmonyMethod(method3), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("✓ Successfully patched Transform.position setter!");
			}
			else
			{
				MelonLogger.Msg($"✗ Failed to find methods - setPos: {setMethod != null}, prefix: {method3 != null}");
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Msg("✗ Transform.position patch failed: " + ex2.Message);
		}
		try
		{
			MethodInfo setMethod2 = typeof(Transform).GetProperty("rotation").GetSetMethod();
			MethodInfo method4 = typeof(TransformRotationPatch).GetMethod("SetRotationPrefix");
			if (setMethod2 != null && method4 != null)
			{
				harmonyInstance.Patch((MethodBase)setMethod2, new HarmonyMethod(method4), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("✓ Successfully patched Transform.rotation setter!");
			}
			else
			{
				MelonLogger.Msg($"✗ Failed to find rotation methods - setRot: {setMethod2 != null}, prefix: {method4 != null}");
			}
		}
		catch (Exception ex3)
		{
			MelonLogger.Msg("✗ Transform.rotation patch failed: " + ex3.Message);
		}
		try
		{
			MethodInfo setMethod3 = typeof(Transform).GetProperty("rotation").GetSetMethod();
			MethodInfo method5 = typeof(CharacterRotationPatch).GetMethod("SetRotationPrefix");
			if (setMethod3 != null && method5 != null)
			{
				harmonyInstance.Patch((MethodBase)setMethod3, new HarmonyMethod(method5), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("✓ Successfully patched Transform.rotation setter for Character Rotation!");
			}
			else
			{
				MelonLogger.Msg($"✗ Failed to find character rotation methods - setRot: {setMethod3 != null}, prefix: {method5 != null}");
			}
		}
		catch (Exception ex4)
		{
			MelonLogger.Msg("✗ Character rotation patch failed: " + ex4.Message);
		}
		try
		{
			MethodInfo setMethod4 = typeof(Image).GetProperty("sprite").GetSetMethod();
			MethodInfo method6 = typeof(SpriteDetectionPatch).GetMethod("Postfix");
			if (setMethod4 != null && method6 != null)
			{
				harmonyInstance.Patch((MethodBase)setMethod4, (HarmonyMethod)null, new HarmonyMethod(method6), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("✓ Successfully patched Image.sprite setter for Bulk Selector!");
			}
			else
			{
				MelonLogger.Msg($"✗ Failed to find sprite methods - setter: {setMethod4 != null}, patch: {method6 != null}");
			}
		}
		catch (Exception ex5)
		{
			MelonLogger.Msg("✗ Image.sprite patch failed: " + ex5.Message);
		}
		try
		{
			Action<string, Type[], Type, string> action = delegate(string methodName, Type[] args, Type patchType, string label)
			{
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Expected O, but got Unknown
				MethodInfo method8 = typeof(Input).GetMethod(methodName, args);
				MethodInfo method9 = patchType.GetMethod("Postfix", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method8 != null && method9 != null)
				{
					harmonyInstance.Patch((MethodBase)method8, (HarmonyMethod)null, new HarmonyMethod(method9), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					MelonLogger.Msg("✓ Patched " + label);
				}
				else
				{
					MelonLogger.Msg($"✗ Failed to patch {label} - target: {method8 != null}, patch: {method9 != null}");
				}
			};
			action("GetKey", new Type[1] { typeof(KeyCode) }, typeof(AutoFishGetKeyPatch), "Input.GetKey(KeyCode) via AutoFishGetKeyPatch");
			action("GetKey", new Type[1] { typeof(string) }, typeof(AutoFishGetKeyStringPatch), "Input.GetKey(string) via AutoFishGetKeyStringPatch");
			action("GetKeyDown", new Type[1] { typeof(KeyCode) }, typeof(AutoFishGetKeyDownPatch), "Input.GetKeyDown(KeyCode) via AutoFishGetKeyDownPatch");
			action("GetKeyDown", new Type[1] { typeof(string) }, typeof(AutoFishGetKeyDownStringPatch), "Input.GetKeyDown(string) via AutoFishGetKeyDownStringPatch");
			action("GetKeyUp", new Type[1] { typeof(KeyCode) }, typeof(AutoFishGetKeyUpPatch), "Input.GetKeyUp(KeyCode) via AutoFishGetKeyUpPatch");
			action("GetKeyUp", new Type[1] { typeof(string) }, typeof(AutoFishGetKeyUpStringPatch), "Input.GetKeyUp(string) via AutoFishGetKeyUpStringPatch");
			action("GetMouseButton", new Type[1] { typeof(int) }, typeof(AutoFishGetMouseButtonPatch), "Input.GetMouseButton(int) via AutoFishGetMouseButtonPatch");
			action("GetMouseButtonDown", new Type[1] { typeof(int) }, typeof(AutoFishGetMouseButtonDownPatch), "Input.GetMouseButtonDown(int) via AutoFishGetMouseButtonDownPatch");
			action("GetMouseButtonUp", new Type[1] { typeof(int) }, typeof(AutoFishGetMouseButtonUpPatch), "Input.GetMouseButtonUp(int) via AutoFishGetMouseButtonUpPatch");
			action("GetAxis", new Type[1] { typeof(string) }, typeof(AutoFishGetAxisPatch), "Input.GetAxis(string) via AutoFishGetAxisPatch");
			action("GetAxisRaw", new Type[1] { typeof(string) }, typeof(AutoFishGetAxisRawPatch), "Input.GetAxisRaw(string) via AutoFishGetAxisRawPatch");
			MethodInfo methodInfo = typeof(Input).GetProperty("mousePosition")?.GetGetMethod();
			MethodInfo method7 = typeof(AutoFishMousePositionPatch).GetMethod("Postfix", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (methodInfo != null && method7 != null)
			{
				harmonyInstance.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(method7), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("✓ Patched Input.mousePosition getter via AutoFishMousePositionPatch");
			}
			else
			{
				MelonLogger.Msg($"✗ Failed to patch Input.mousePosition getter - target: {methodInfo != null}, patch: {method7 != null}");
			}
		}
		catch (Exception ex6)
		{
			MelonLogger.Msg("✗ AutoFish input patch registration failed: " + ex6.Message);
		}
		MelonLogger.Msg("=== Patch Attempt Complete ===");
		try
		{
			autoFishLogic = new AutoFishLogic(() => GameObject.Find("p_player_skeleton(Clone)"));
			autoFishFarm = new AutoFishFarm(autoFishLogic, delegate(Vector3 pos)
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				TeleportToLocation(pos, Quaternion.identity);
			});
			MelonLogger.Msg("✓ AutoFish subsystem instantiated.");
		}
		catch (Exception ex7)
		{
			MelonLogger.Msg("✗ AutoFish init failed: " + ex7.Message);
		}
		try
		{
			if (autoFishFarm != null)
			{
				if (saved_autoFishScanTimeout > 0f)
				{
					autoFishFarm.scanTimeout = saved_autoFishScanTimeout;
				}
				if (saved_autoFishTeleportDelay > 0f)
				{
					autoFishFarm.teleportDelay = saved_autoFishTeleportDelay;
				}
			}
			if (autoFishLogic != null)
			{
				if (saved_autoFishFishShadowDetectRange > 0f)
				{
					autoFishLogic.fishShadowDetectRange = saved_autoFishFishShadowDetectRange;
				}
				if (saved_autoFishReelMaxDuration > 0f)
				{
					autoFishLogic.reelMaxDuration = saved_autoFishReelMaxDuration;
				}
				if (saved_autoFishReelHoldDuration > 0f)
				{
					autoFishLogic.reelHoldDuration = saved_autoFishReelHoldDuration;
				}
				if (saved_autoFishReelPauseDuration > 0f)
				{
					autoFishLogic.reelPauseDuration = saved_autoFishReelPauseDuration;
				}
			}
		}
		catch
		{
		}
	}

	public override void OnLateUpdate()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (monitorPosition)
		{
			GameObject val = GameObject.Find("p_player_skeleton(Clone)");
			if ((Object)(object)val != (Object)null)
			{
				Vector3 position = val.transform.position;
				if (Vector3.Distance(position, lastKnownPosition) > 0.01f)
				{
					MelonLogger.Msg($"[POSITION CHANGED] From {lastKnownPosition} to {position}");
					lastKnownPosition = position;
				}
			}
		}
		if (OverrideCameraPosition && cameraOverrideFramesRemaining > 0)
		{
			GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/Main Camera");
			if ((Object)(object)val2 != (Object)null)
			{
				val2.transform.position = CameraOverridePos;
				val2.transform.rotation = CameraOverrideRot;
			}
			cameraOverrideFramesRemaining--;
			if (cameraOverrideFramesRemaining <= 0)
			{
				OverrideCameraPosition = false;
			}
		}
		if (customCameraFOVEnabled)
		{
			ApplyCameraFOV();
		}
	}

	public override void OnUpdate()
	{
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Invalid comparison between Unknown and I4
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1181: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1339: Unknown result type (might be due to invalid IL or missing references)
		UpdateGameUiClickBlockState();
		if (OverridePlayerPosition && teleportFramesRemaining > 0)
		{
			teleportFramesRemaining--;
			if (teleportFramesRemaining <= 0)
			{
				OverridePlayerPosition = false;
			}
		}
		SyncTeleportPosition();
		try
		{
			CheckToastPanel();
		}
		catch
		{
		}
		if (OverridePlayerRotation && playerRotationFramesRemaining > 0)
		{
			playerRotationFramesRemaining--;
			GameObject player = GetPlayer();
			if ((Object)(object)player != (Object)null)
			{
				player.transform.rotation = PlayerOverrideRot;
			}
			if (playerRotationFramesRemaining <= 0)
			{
				OverridePlayerRotation = false;
			}
		}
		if (noclipEnabled)
		{
			GameObject player2 = GetPlayer();
			if ((Object)(object)player2 != (Object)null)
			{
				Vector3 val = Vector3.zero;
				Camera main = Camera.main;
				if ((Object)(object)main != (Object)null)
				{
					Vector3 forward = ((Component)main).transform.forward;
					Vector3 right = ((Component)main).transform.right;
					forward.y = 0f;
					right.y = 0f;
					((Vector3)(ref forward)).Normalize();
					((Vector3)(ref right)).Normalize();
					if (Input.GetKey((KeyCode)119))
					{
						val += forward;
					}
					if (Input.GetKey((KeyCode)115))
					{
						val -= forward;
					}
					if (Input.GetKey((KeyCode)97))
					{
						val -= right;
					}
					if (Input.GetKey((KeyCode)100))
					{
						val += right;
					}
				}
				else
				{
					if (Input.GetKey((KeyCode)119))
					{
						val += Vector3.forward;
					}
					if (Input.GetKey((KeyCode)115))
					{
						val += Vector3.back;
					}
					if (Input.GetKey((KeyCode)97))
					{
						val += Vector3.left;
					}
					if (Input.GetKey((KeyCode)100))
					{
						val += Vector3.right;
					}
				}
				if (Input.GetKey((KeyCode)32))
				{
					val += Vector3.up;
				}
				if (Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)305))
				{
					val -= Vector3.up;
				}
				float num = noclipSpeed;
				if (Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303))
				{
					num *= noclipBoostMultiplier;
				}
				if (val != Vector3.zero)
				{
					((Vector3)(ref val)).Normalize();
					Vector3 overridePosition = player2.transform.position + val * num * Time.deltaTime;
					OverridePlayerPosition = true;
					OverridePosition = overridePosition;
				}
			}
		}
		if (string.IsNullOrEmpty(keyBindingActive) && Time.unscaledTime - keyBindAssignedAt >= 0.2f)
		{
			if (Input.GetKeyDown(keyToggleMenu))
			{
				showMenu = !showMenu;
				blockInputReleaseUntil = Time.unscaledTime + 0.18f;
			}
			if (Input.GetKeyDown(keyToggleRadar))
			{
				ToggleRadar();
				AddMenuNotification("Radar " + (isRadarActive ? "Enabled" : "Disabled"), isRadarActive ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyAutoForaging))
			{
				autoFarmEnabled = !autoFarmEnabled;
				MelonLogger.Msg("Auto Collect " + (autoFarmEnabled ? "Enabled" : "Disabled"));
				AddMenuNotification("Auto Foraging " + (autoFarmEnabled ? "Enabled" : "Disabled"), autoFarmEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyAuraFarm))
			{
				SetAuraFarmEnabled(!auraFarmEnabled);
			}
			if (Input.GetKeyDown(keyAutoFish))
			{
				if (autoFishLogic != null)
				{
					autoFishLogic.ToggleAutoFish();
					AddMenuNotification("Auto Fish " + (autoFishLogic.autoFishEnabled ? "Enabled" : "Disabled"), autoFishLogic.autoFishEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
				}
				else
				{
					AddMenuNotification("Auto Fish subsystem not initialized", new Color(1f, 0.55f, 0.55f));
				}
			}
			if (Input.GetKeyDown(keyAutoFishingTeleport))
			{
				if (autoFishFarm != null)
				{
					autoFishFarm.ToggleFarm();
					AddMenuNotification("Auto Fishing (Teleport) " + (autoFishFarm.farmEnabled ? "Enabled" : "Disabled"), autoFishFarm.farmEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
				}
				else
				{
					AddMenuNotification("Auto Fishing (Teleport) subsystem not initialized", new Color(1f, 0.55f, 0.55f));
				}
			}
			if (Input.GetKeyDown(keyAutoCook))
			{
				if (autoCookEnabled)
				{
					StopAutoCookInternal("Disabled");
				}
				else
				{
					StartAutoCookInternal();
				}
			}
			if (Input.GetKeyDown(keyBypassUI))
			{
				bypassEnabled = !bypassEnabled;
				MelonLogger.Msg("Bypass UI/Skeleton " + (bypassEnabled ? "Enabled" : "Disabled"));
				RunBypassLogic(bypassEnabled);
				AddMenuNotification("Bypass UI " + (bypassEnabled ? "Enabled" : "Disabled"), bypassEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyBypassOverlap))
			{
				bypassOverlapEnabled = !bypassOverlapEnabled;
				bypassOverlapEnabledStatic = bypassOverlapEnabled;
				if (bypassOverlapEnabled && !bypassOverlapPatched)
				{
					EnsureBypassPatched();
				}
				AddMenuNotification("Bypass Overlap " + (bypassOverlapEnabled ? "Enabled" : "Disabled"), bypassOverlapEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyBirdVacuum))
			{
				birdVacuumEnabled = !birdVacuumEnabled;
				AddMenuNotification("Bird Vacuum " + (birdVacuumEnabled ? "Enabled" : "Disabled"), birdVacuumEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyDisableAll))
			{
				autoFarmEnabled = false;
				autoFarmActive = false;
				farmState = AutoFarmState.Idle;
				autoFarmAutoStopAt = -1f;
				SetAuraFarmEnabled(enabled: false);
				bypassEnabled = false;
				antiAfkEnabled = false;
				StopAutoCookInternal("Disabled");
				pendingToolEquipType = 0;
				isAutoEating = false;
				StopTreeFarm("Stopped");
				noclipEnabled = false;
				OverridePlayerPosition = false;
				noclipBoostMultiplier = 2f;
				gameSpeed = 1f;
				Time.timeScale = 1f;
				StopAllAutoFishing();
				autoResourceFarmEnabled = false;
				autoResourceFarmAutoStopAt = -1f;
				ResetResourceFarmState();
				resourceJustArrived = false;
				SimulateFKeyHeld = false;
				SimulateFKeyDown = false;
				SimulateFKeyUp = false;
				fKeySimFrame = 0;
				try
				{
					InsectFarm.ForceStop(this);
				}
				catch (Exception ex)
				{
					MelonLogger.Msg("[DisableAll] Failed to stop Insect Farm: " + ex.Message);
				}
				MelonLogger.Msg("All features disabled and game speed reset");
				AddMenuNotification("All features disabled", new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyInspectPlayer))
			{
				InspectPlayerComponents();
			}
			if (Input.GetKeyDown(keyInspectMove))
			{
				InspectMovementComponent();
			}
			if (Input.GetKeyDown(keyAutoRepair))
			{
				if (!isRepairing && !isAutoEating)
				{
					MelonLogger.Msg("[AutoRepair] Hotkey requested StartRepair");
					StartRepair();
					AddMenuNotification("Auto Repair started", new Color(0.45f, 1f, 0.55f));
				}
				else
				{
					AddMenuNotification("Auto Repair already running", new Color(1f, 0.55f, 0.55f));
				}
			}
			if (Input.GetKeyDown(keyAutoEat))
			{
				if (!isRepairing && !isAutoEating)
				{
					StartAutoEat();
					AddMenuNotification("Auto Eat started (" + autoEatFoodOptions[autoEatFoodType] + ")", new Color(0.45f, 1f, 0.55f));
				}
				else
				{
					AddMenuNotification("Auto Eat already running", new Color(1f, 0.55f, 0.55f));
				}
			}
			if (Input.GetKeyDown(keyAntiAfk))
			{
				antiAfkEnabled = !antiAfkEnabled;
				lastAntiAfkPulseAt = Time.unscaledTime;
				AutoFishLogic.SimulateMouseButton0 = false;
				AutoFishLogic.SimulateMouseButton0Down = false;
				antiAfkMouseDownClearAt = 0f;
				antiAfkMouseHoldClearAt = 0f;
				SaveKeybinds(showNotification: false);
				AddMenuNotification("Anti AFK " + (antiAfkEnabled ? "Enabled" : "Disabled"), antiAfkEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (isListeningForAutoSnowHotkey)
			{
				foreach (KeyCode value in Enum.GetValues(typeof(KeyCode)))
				{
					if (Input.GetKeyDown(value) && (int)value != 27)
					{
						autoSnowHotkey = value;
						isListeningForAutoSnowHotkey = false;
						AddMenuNotification($"Auto Snow Hotkey set: {(object)value}", new Color(0.45f, 1f, 0.55f));
						break;
					}
				}
			}
			else if (Input.GetKeyDown(autoSnowHotkey))
			{
				autoSnowEnabled = !autoSnowEnabled;
				if (!autoSnowEnabled)
				{
					snowWidgetQueue.Clear();
				}
				AddMenuNotification("Auto Snow Sculpture " + (autoSnowEnabled ? "Enabled" : "Disabled"), autoSnowEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyAutoJoinFriend))
			{
				StartLobbyAutoJoinFriend("Hotkey triggered");
			}
			if (Input.GetKeyDown(keyJoinPublic))
			{
				autoJoinFriendEnabled = false;
				autoClickStartEnabled = false;
				bool flag = ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)/AniRoot@queueanimation/startGame@btn");
				AddMenuNotification("Join Public: " + (flag ? "Clicked" : "Button not found"), flag ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			if (Input.GetKeyDown(keyJoinMyTown))
			{
				StartLobbyAutoJoinMyTown("Hotkey triggered");
			}
			if (Input.GetKeyDown(keyNoclip))
			{
				noclipEnabled = !noclipEnabled;
				if (noclipEnabled)
				{
					GameObject player3 = GetPlayer();
					if ((Object)(object)player3 != (Object)null)
					{
						OverridePosition = player3.transform.position;
					}
					OverridePlayerPosition = true;
					AddMenuNotification("Noclip: ENABLED", new Color(0.45f, 1f, 0.55f));
				}
				else
				{
					OverridePlayerPosition = false;
					AddMenuNotification("Noclip: DISABLED", new Color(1f, 0.55f, 0.55f));
				}
			}
			if (Input.GetKeyDown(keyGameSpeed1x))
			{
				gameSpeed = 1f;
				Time.timeScale = 1f;
				AddMenuNotification("Game Speed: 1x", new Color(0.45f, 1f, 0.55f));
			}
			if (Input.GetKeyDown(keyGameSpeed2x))
			{
				gameSpeed = 2f;
				Time.timeScale = 2f;
				AddMenuNotification("Game Speed: 2x", new Color(0.45f, 1f, 0.55f));
			}
			if (Input.GetKeyDown(keyGameSpeed5x))
			{
				gameSpeed = 5f;
				Time.timeScale = 5f;
				AddMenuNotification("Game Speed: 5x", new Color(0.45f, 1f, 0.55f));
			}
			if (Input.GetKeyDown(keyGameSpeed10x))
			{
				gameSpeed = 10f;
				Time.timeScale = 10f;
				AddMenuNotification("Game Speed: 10x", new Color(0.45f, 1f, 0.55f));
			}
			if (Input.GetKeyDown(keyEquipAxe))
			{
				StartToolEquipRequest(1);
				AddMenuNotification("Equipping Axe", new Color(0.45f, 1f, 0.55f));
			}
			if (Input.GetKeyDown(keyEquipNet))
			{
				StartToolEquipRequest(2);
				AddMenuNotification("Equipping Net", new Color(0.45f, 1f, 0.55f));
			}
			if (Input.GetKeyDown(keyEquipRod))
			{
				StartToolEquipRequest(3);
				AddMenuNotification("Equipping Rod", new Color(0.45f, 1f, 0.55f));
			}
		}
		RunAntiAfkTick();
		if (antiAfkMouseDownClearAt > 0f && Time.unscaledTime >= antiAfkMouseDownClearAt)
		{
			AutoFishLogic.SimulateMouseButton0Down = false;
			antiAfkMouseDownClearAt = 0f;
		}
		if (antiAfkMouseHoldClearAt > 0f && Time.unscaledTime >= antiAfkMouseHoldClearAt)
		{
			AutoFishLogic.SimulateMouseButton0 = false;
			antiAfkMouseHoldClearAt = 0f;
		}
		if (Time.time - lastNotificationCheck > 2f)
		{
			lastNotificationCheck = Time.time;
			if (CheckForDurabilityNotification() && !isRepairing && !isAutoEating)
			{
				MelonLogger.Msg("[AutoRepair] Durability toast requested StartRepair");
				lastStartWasAutoRepair = true;
				StartRepair();
				resourceRepairPauseUntil = Time.time + resourceAutoRepairPauseSeconds;
				AddMenuNotification($"Auto Repair triggered by durability notification — pausing farm for {resourceAutoRepairPauseSeconds:F0}s", new Color(0.45f, 1f, 0.55f));
			}
			if (CheckForEnergyNotification() && !isRepairing && !isAutoEating)
			{
				StartAutoEat();
				AddMenuNotification("Auto Eat triggered by energy low toast (" + autoEatFoodOptions[autoEatFoodType] + ")", new Color(0.45f, 1f, 0.55f));
			}
		}
		UpdateIdDisplay();
		if (isRepairing && Time.time >= stepTimer)
		{
			ExecuteRepairStep();
		}
		if (isAutoEating && Time.time >= autoEatStepTimer)
		{
			ExecuteAutoEatStep();
		}
		if (showMeteorESP && Time.frameCount % 60 == 0)
		{
			ScanMeteorites();
		}
		if (nextSimulatedFKeyClearAt > 0f && Time.unscaledTime >= nextSimulatedFKeyClearAt)
		{
			SimulateFKeyDown = false;
			SimulateFKeyHeld = false;
			SimulateFKeyUp = true;
			nextSimulatedFKeyClearAt = 0f;
			nextSimulatedFKeyUpClearAt = Time.unscaledTime + 0.05f;
		}
		if (nextSimulatedFKeyUpClearAt > 0f && Time.unscaledTime >= nextSimulatedFKeyUpClearAt)
		{
			SimulateFKeyUp = false;
			nextSimulatedFKeyUpClearAt = 0f;
		}
		if (Math.Abs(Time.timeScale - gameSpeed) > 0.05f)
		{
			Time.timeScale = gameSpeed;
		}
		if (autoFarmEnabled && Time.time > nextFarmTime)
		{
			nextFarmTime = Time.time + farmPeriod;
			RunAutoCollectLogic();
		}
		if (autoCookEnabled)
		{
			if (enablePlayerDetection && !cookingCleanupMode && Time.unscaledTime - lastPlayerDetectionCheckAt >= 3f)
			{
				lastPlayerDetectionCheckAt = Time.unscaledTime;
				float nearestPlayerDistance = GetNearestPlayerDistance();
				if (nearestPlayerDistance < 25f)
				{
					cookingCleanupMode = true;
					MelonLogger.Msg($"[Cooking] ⚠\ufe0f PLAYER DETECTED ({nearestPlayerDistance:F0}m) - Starting cleanup!");
				}
			}
			if (Time.time >= nextCookTime)
			{
				RunAutoCookLogic();
				nextCookTime = Time.time + 0.2f;
			}
			if (autoCookEnabled && autoCookAutoStopEnabled && autoCookAutoStopAt > 0f && Time.unscaledTime >= autoCookAutoStopAt)
			{
				StopAutoCookInternal("auto-stopped (timer)");
				AddMenuNotification("Auto Cook auto-stopped (timer)", new Color(1f, 0.75f, 0.45f));
			}
		}
		UpdateCookMovement();
		if (autoSnowEnabled)
		{
			RunAutoSnowLogic();
		}
		if (autoSculptureIconRapidEnabled)
		{
			RunSculptIconRapid();
		}
		if (autoBuyEnabled && Time.unscaledTime >= nextAutoBuyLogicTime)
		{
			nextAutoBuyLogicTime = Time.unscaledTime + 0.05f;
			RunAutoBuyLogic();
		}
		ProcessPendingToolEquipRequest();
		RunTreeFarmLogic();
		RunLobbyAutoActions();
		RunBypassLogic(bypassEnabled);
		if (birdVacuumEnabled)
		{
			VacuumBirds();
		}
		CheckManualBlueberryCollection();
		CheckManualRaspberryCollection();
		SyncNearbyLiveResourceCooldowns();
		if (isRadarActive)
		{
			if (Time.unscaledTime - lastScanTime > 2f)
			{
				RunRadar();
				lastScanTime = Time.unscaledTime;
			}
			UpdateMarkers();
			if (isRadarActive)
			{
				CleanupExpiredCooldowns();
			}
		}
		if (autoFarmActive)
		{
			RunAutoFarmLogic();
			if (autoFarmAutoStopEnabled && autoFarmAutoStopAt > 0f && Time.unscaledTime >= autoFarmAutoStopAt)
			{
				ToggleAutoFarm();
				AddMenuNotification("Auto Farm auto-stopped (timer)", new Color(1f, 0.75f, 0.45f));
			}
		}
		try
		{
			UpdateAuraFarm();
			autoFishLogic?.Update();
			autoFishFarm?.Update();
			try
			{
				if (autoFishFarm != null && autoFishFarm.farmEnabled && autoFishFarmAutoStopEnabled && autoFishFarmAutoStopAt > 0f && Time.unscaledTime >= autoFishFarmAutoStopAt)
				{
					autoFishFarm.StopFarm();
					AddMenuNotification("Auto Fishing Farm auto-stopped (timer)", new Color(1f, 0.75f, 0.45f));
					autoFishFarmAutoStopAt = -1f;
				}
			}
			catch (Exception ex2)
			{
				MelonLogger.Msg("[AutoFishFarm] Auto-stop check error: " + ex2.Message);
			}
			try
			{
				InsectFarm.Update(this);
			}
			catch (Exception ex3)
			{
				MelonLogger.Msg("[InsectFarm] Update error: " + ex3.Message);
			}
			try
			{
				UpdateResourceFarm();
			}
			catch (Exception ex4)
			{
				MelonLogger.Msg("[ResourceFarm] Update error: " + ex4.Message);
			}
		}
		catch (Exception ex5)
		{
			MelonLogger.Msg("✗ AutoFish update error: " + ex5.Message);
		}
	}

	public override void OnGUI()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		GUI.color = Color.white;
		GUI.backgroundColor = Color.white;
		GUI.contentColor = Color.white;
		EnsureThemeStyles();
		if (showMeteorESP)
		{
			GUI.backgroundColor = new Color(1f, 0.6f, 0f);
			GUI.color = Color.white;
			GUI.Box(new Rect((float)Screen.width / 2f - 75f, 20f, 150f, 25f), $"Meteors Found: {meteorList.Count}");
			GUI.backgroundColor = Color.white;
			foreach (GameObject meteor in meteorList)
			{
				if (!((Object)(object)meteor == (Object)null))
				{
					Vector3 val = Camera.main.WorldToScreenPoint(meteor.transform.position);
					if (val.z > 0f)
					{
						float num = Vector3.Distance(((Component)Camera.main).transform.position, meteor.transform.position);
						GUI.color = new Color(1f, 0.6f, 0f);
						GUI.Box(new Rect(val.x - 25f, (float)Screen.height - val.y - 25f, 50f, 50f), "");
						GUI.color = Color.white;
						GUI.Label(new Rect(val.x - 40f, (float)Screen.height - val.y - 45f, 100f, 20f), $"Meteor [{num:F0}m]");
					}
				}
			}
		}
		GUI.color = Color.white;
		if (!showMenu)
		{
			wasMouseOverMenuLastFrame = false;
		}
		else
		{
			targetWindowWidth = 1180f;
			targetWindowHeight = 720f;
			if (Mathf.Abs(((Rect)(ref windowRect)).height - targetWindowHeight) > 1f)
			{
				((Rect)(ref windowRect)).height = Mathf.Lerp(((Rect)(ref windowRect)).height, targetWindowHeight, Time.unscaledDeltaTime * 10f);
			}
			if (Mathf.Abs(((Rect)(ref windowRect)).width - targetWindowWidth) > 1f)
			{
				((Rect)(ref windowRect)).width = Mathf.Lerp(((Rect)(ref windowRect)).width, targetWindowWidth, Time.unscaledDeltaTime * 10f);
			}
			Color color = GUI.color;
			Color backgroundColor = GUI.backgroundColor;
			Color contentColor = GUI.contentColor;
			try
			{
				GUI.color = Color.white;
				GUI.backgroundColor = Color.white;
				GUI.contentColor = Color.white;
				windowRect = GUI.Window(0, windowRect, WindowFunction.op_Implicit((Action<int>)DrawWindow), "", themeWindowStyle ?? GUI.skin.window);
			}
			finally
			{
				GUI.color = color;
				GUI.backgroundColor = backgroundColor;
				GUI.contentColor = contentColor;
			}
			Vector2 val2 = default(Vector2);
			((Vector2)(ref val2))._002Ector(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
			wasMouseOverMenuLastFrame = ((Rect)(ref windowRect)).Contains(val2);
			if (wasMouseOverMenuLastFrame)
			{
				Event current2 = Event.current;
				if (current2 != null && current2.isMouse)
				{
					current2.Use();
				}
			}
		}
		if (showStatusOverlay)
		{
			float num2 = 320f;
			float num3 = 420f;
			float num4 = 20f;
			float num5 = (float)Screen.height * 0.5f - num3 * 0.5f;
			Rect val3 = default(Rect);
			((Rect)(ref val3))._002Ector(num4, num5, num2, num3);
			Color color2 = GUI.color;
			GUI.color = new Color(uiPanelR, uiPanelG, uiPanelB, Mathf.Clamp01(uiPanelAlpha * 0.85f));
			GUI.DrawTexture(val3, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = color2;
			Rect panelRect = default(Rect);
			((Rect)(ref panelRect))._002Ector(((Rect)(ref val3)).x + 12f, ((Rect)(ref val3)).y + 12f, ((Rect)(ref val3)).width - 24f, ((Rect)(ref val3)).height - 24f);
			DrawStatusOverlay(panelRect);
		}
		DrawMenuNotifications(new Rect((float)Screen.width - 280f, 14f, 260f, (float)Screen.height - 20f));
	}

	private void DrawWindow(int windowID)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected O, but got Unknown
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected O, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Expected O, but got Unknown
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Expected O, but got Unknown
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Expected O, but got Unknown
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Expected O, but got Unknown
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		GUI.DragWindow(new Rect(0f, 0f, ((Rect)(ref windowRect)).width, 30f));
		Color val = default(Color);
		((Color)(ref val))._002Ector(uiAccentR, uiAccentG, uiAccentB);
		Color fill = default(Color);
		((Color)(ref fill))._002Ector(uiPanelR, uiPanelG, uiPanelB, uiPanelAlpha);
		Color val2 = default(Color);
		((Color)(ref val2))._002Ector(uiContentR, uiContentG, uiContentB, uiContentAlpha);
		Color val3 = default(Color);
		((Color)(ref val3))._002Ector(1f, 1f, 1f, Mathf.Clamp(0.025f + uiPanelAlpha * 0.02f, 0.03f, 0.06f));
		Rect val4 = default(Rect);
		((Rect)(ref val4))._002Ector(0f, 0f, ((Rect)(ref windowRect)).width, ((Rect)(ref windowRect)).height);
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(((Rect)(ref val4)).x, ((Rect)(ref val4)).y, 190f, ((Rect)(ref val4)).height);
		Rect rect2 = default(Rect);
		((Rect)(ref rect2))._002Ector(((Rect)(ref rect)).xMax + 10f, ((Rect)(ref val4)).y, ((Rect)(ref val4)).width - ((Rect)(ref rect)).width - 10f, ((Rect)(ref val4)).height);
		Rect val5 = default(Rect);
		((Rect)(ref val5))._002Ector(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width, 48f);
		Rect val6 = default(Rect);
		((Rect)(ref val6))._002Ector(((Rect)(ref rect)).x, ((Rect)(ref rect)).yMax - 48f, ((Rect)(ref rect)).width, 48f);
		Rect val7 = default(Rect);
		((Rect)(ref val7))._002Ector(((Rect)(ref rect)).x + 16f, ((Rect)(ref val5)).yMax + 28f, ((Rect)(ref rect)).width - 32f, ((Rect)(ref rect)).height - 156f);
		Rect rect3 = default(Rect);
		((Rect)(ref rect3))._002Ector(((Rect)(ref rect2)).x, ((Rect)(ref rect2)).y, ((Rect)(ref rect2)).width, 48f);
		Rect val8 = default(Rect);
		((Rect)(ref val8))._002Ector(((Rect)(ref rect2)).x + 22f, ((Rect)(ref rect3)).yMax + 18f, ((Rect)(ref rect2)).width - 44f, 28f);
		DrawRoundedPanel(rect, 10f, fill, Color.clear, 0f, Color.clear);
		DrawRoundedPanel(rect2, 10f, fill, Color.clear, 0f, Color.clear);
		DrawRoundedPanel(val5, 10f, new Color(val2.r, val2.g, val2.b, 0.92f), Color.clear, 0f, Color.clear);
		DrawRoundedPanel(val6, 10f, new Color(val2.r, val2.g, val2.b, 0.92f), Color.clear, 0f, Color.clear);
		DrawRoundedPanel(rect3, 10f, new Color(val2.r, val2.g, val2.b, 0.92f), Color.clear, 0f, Color.clear);
		GUI.color = new Color(val.r, val.g, val.b, 0.95f);
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref val5)).yMax - 1f, ((Rect)(ref rect)).width, 1.5f), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref val6)).y, ((Rect)(ref rect)).width, 1.5f), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect2)).x, ((Rect)(ref rect3)).yMax - 1f, ((Rect)(ref rect2)).width, 1.5f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUIStyle val9 = new GUIStyle(GUI.skin.label);
		val9.fontSize = 16;
		val9.fontStyle = (FontStyle)1;
		val9.alignment = (TextAnchor)4;
		val9.normal.textColor = new Color(uiTextR, uiTextG, uiTextB, 0.92f);
		GUI.Label(val5, "HEARTOPIA", val9);
		GUIStyle val10 = new GUIStyle(GUI.skin.label);
		val10.fontSize = 10;
		val10.fontStyle = (FontStyle)1;
		val10.alignment = (TextAnchor)4;
		val10.normal.textColor = new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB, 0.85f);
		GUI.Label(val6, "Rayyy", val10);
		GUIStyle val11 = new GUIStyle(GUI.skin.label);
		val11.fontSize = 21;
		val11.fontStyle = (FontStyle)1;
		val11.alignment = (TextAnchor)3;
		val11.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
		GUI.Label(new Rect(((Rect)(ref rect3)).x + 18f, ((Rect)(ref rect3)).y + 2f, ((Rect)(ref rect3)).width - 200f, ((Rect)(ref rect3)).height - 4f), GetSelectedTabHeader(), val11);
		Rect[] array = (Rect[])(object)new Rect[7]
		{
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y, ((Rect)(ref val7)).width, 40f),
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y + 56f, ((Rect)(ref val7)).width, 40f),
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y + 112f, ((Rect)(ref val7)).width, 40f),
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y + 168f, ((Rect)(ref val7)).width, 40f),
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y + 224f, ((Rect)(ref val7)).width, 40f),
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y + 280f, ((Rect)(ref val7)).width, 40f),
			new Rect(((Rect)(ref val7)).x, ((Rect)(ref val7)).y + 336f, ((Rect)(ref val7)).width, 40f)
		};
		DrawSidebarTabButton(array[0], "Self", 0);
		DrawSidebarTabButton(array[1], "Resource Gathering", 2);
		DrawSidebarTabButton(array[2], "Features", 3);
		DrawSidebarTabButton(array[3], "Radar", 4);
		DrawSidebarTabButton(array[4], "Teleport", 5);
		DrawSidebarTabButton(array[5], "Items Selector", 6);
		DrawSidebarTabButton(array[6], "Settings", 7);
		List<(string, Func<bool>, Action)> activeTopSubTabs = GetActiveTopSubTabs();
		if (activeTopSubTabs.Count > 0)
		{
			float num = ((Rect)(ref val8)).x;
			Rect val12 = default(Rect);
			for (int i = 0; i < activeTopSubTabs.Count; i++)
			{
				(string, Func<bool>, Action) tuple = activeTopSubTabs[i];
				float num2 = Mathf.Max(82f, Mathf.Min(126f, 28f + (float)tuple.Item1.Length * 7.7f));
				((Rect)(ref val12))._002Ector(num, ((Rect)(ref val8)).y, num2, ((Rect)(ref val8)).height);
				bool flag = tuple.Item2();
				GUIStyle val13 = new GUIStyle(GUI.skin.label);
				val13.fontSize = 11;
				val13.fontStyle = (FontStyle)1;
				val13.alignment = (TextAnchor)4;
				val13.normal.textColor = (Color)(flag ? val : new Color(uiMainTabTextR, uiMainTabTextG, uiMainTabTextB, 0.72f));
				if (GUI.Button(val12, "", GUIStyle.none))
				{
					tuple.Item3();
				}
				GUI.Label(val12, tuple.Item1, val13);
				if (flag)
				{
					GUI.color = val;
					GUI.DrawTexture(new Rect(((Rect)(ref val12)).x + 10f, ((Rect)(ref val12)).yMax - 2f, ((Rect)(ref val12)).width - 20f, 3f), (Texture)(object)Texture2D.whiteTexture);
					GUI.color = Color.white;
				}
				num += num2 + 10f;
			}
		}
		GUI.color = new Color(1f, 1f, 1f, 0.03f);
		GUI.DrawTexture(new Rect(((Rect)(ref val8)).x, ((Rect)(ref val8)).yMax + 8f, ((Rect)(ref rect2)).width - 44f, 1f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUIStyle val14 = new GUIStyle(GUI.skin.label);
		val14.fontSize = 13;
		val14.fontStyle = (FontStyle)1;
		val14.normal.textColor = val;
		float num3 = ((Rect)(ref val8)).yMax + 32f;
		float num4 = ((Rect)(ref rect2)).yMax - num3 - 20f;
		float num5 = 10f;
		Rect rect4 = default(Rect);
		((Rect)(ref rect4))._002Ector(((Rect)(ref rect2)).x, num3 + num5, ((Rect)(ref rect2)).width - 290f, num4 - num5);
		Rect val15 = default(Rect);
		((Rect)(ref val15))._002Ector(((Rect)(ref rect4)).xMax, num3 + num5, ((Rect)(ref rect2)).xMax - ((Rect)(ref rect4)).xMax, num4 - num5);
		Color fill2 = default(Color);
		((Color)(ref fill2))._002Ector(uiContentR, uiContentG, uiContentB, Mathf.Clamp(uiPanelAlpha * 0.92f, 0.15f, 1f));
		Color fill3 = default(Color);
		((Color)(ref fill3))._002Ector(uiContentR, uiContentG, uiContentB, Mathf.Clamp(uiPanelAlpha * 0.96f, 0.15f, 1f));
		DrawRoundedPanel(rect4, 10f, fill2, Color.clear, 0f, Color.clear);
		GUI.color = new Color(val.r, val.g, val.b, 0.9f);
		GUI.DrawTexture(new Rect(((Rect)(ref rect4)).x, ((Rect)(ref rect4)).y, ((Rect)(ref rect4)).width, 1.5f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = val3;
		GUI.DrawTexture(new Rect(((Rect)(ref rect4)).x, ((Rect)(ref rect4)).y + 1f, 1f, ((Rect)(ref rect4)).height - 1f), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect4)).xMax - 1f, ((Rect)(ref rect4)).y + 1f, 1f, ((Rect)(ref rect4)).height - 1f), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect4)).x, ((Rect)(ref rect4)).yMax - 1f, ((Rect)(ref rect4)).width, 1f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		DrawExentriSectionPanel(val15, val, fill3, val3);
		GUI.Label(new Rect(((Rect)(ref val15)).x + 14f, ((Rect)(ref val15)).y + 12f, ((Rect)(ref val15)).width - 28f, 20f), "STATUS", val14);
		GUIStyle val16 = new GUIStyle(GUI.skin.label);
		val16.fontSize = 11;
		val16.fontStyle = (FontStyle)2;
		val16.normal.textColor = new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB, 0.72f);
		GUI.Label(new Rect(((Rect)(ref val15)).x + 14f, ((Rect)(ref val15)).y + 34f, ((Rect)(ref val15)).width - 28f, 18f), "Live features", val16);
		Rect val17 = default(Rect);
		((Rect)(ref val17))._002Ector(((Rect)(ref rect4)).x + 28f, ((Rect)(ref rect4)).y + 12f, ((Rect)(ref rect4)).width - 36f, ((Rect)(ref rect4)).height - 18f);
		GUI.BeginGroup(val17);
		try
		{
			float num6 = GetSelectedTabEstimatedHeight() + 30f;
			float num7 = ((Rect)(ref val17)).width - 18f;
			tabScrollPos = GUI.BeginScrollView(new Rect(0f, 0f, ((Rect)(ref val17)).width, ((Rect)(ref val17)).height), tabScrollPos, new Rect(0f, 0f, num7, num6), GUIStyle.none, GUI.skin.verticalScrollbar);
			int startY = 10;
			if (selectedTab == 0)
			{
				DrawSelfTab(startY);
			}
			else if (selectedTab == 2)
			{
				DrawAutoFarmTab(startY);
			}
			else if (selectedTab == 3)
			{
				DrawAutomationTab(startY);
			}
			else if (selectedTab == 4)
			{
				DrawRadarTab(startY);
			}
			else if (selectedTab == 5)
			{
				DrawTeleportTab(startY);
			}
			else if (selectedTab == 6)
			{
				DrawBulkSelectorTab(startY);
			}
			else if (selectedTab == 7)
			{
				DrawSettingsTab(startY);
			}
			GUI.EndScrollView();
		}
		finally
		{
			GUI.EndGroup();
		}
		DrawQuickStatusPanel(val15);
	}

	private void DrawCardOutline(Rect rect, float thickness = 1f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		Color color2 = new Color(1f, 1f, 1f, Mathf.Clamp(0.06f + uiPanelAlpha * 0.1f, 0.08f, 0.18f));
		Color color3 = default(Color);
		((Color)(ref color3))._002Ector(uiAccentR, uiAccentG, uiAccentB, Mathf.Clamp(0.28f + uiPanelAlpha * 0.28f, 0.25f, 0.6f));
		Color color4 = default(Color);
		((Color)(ref color4))._002Ector(0f, 0f, 0f, 0.28f);
		GUI.color = color2;
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width, thickness), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).yMax - thickness, ((Rect)(ref rect)).width, thickness), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, thickness, ((Rect)(ref rect)).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).xMax - thickness, ((Rect)(ref rect)).y, thickness, ((Rect)(ref rect)).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color3;
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x + 1f, ((Rect)(ref rect)).y + 1f, ((Rect)(ref rect)).width - 2f, 1f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color4;
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x + 1f, ((Rect)(ref rect)).yMax - 1f, ((Rect)(ref rect)).width - 2f, 1f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
	}

	private void DrawRoundedPanel(Rect rect, float radius, Color fill, Color border, float borderWidth, Color topAccent)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		EnsureUiPrimitiveTextures();
		float num = Mathf.Clamp(radius, 0f, Mathf.Min(((Rect)(ref rect)).width, ((Rect)(ref rect)).height) * 0.5f);
		if (num <= 0.5f)
		{
			GUI.color = fill;
			GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
		}
		else
		{
			float num2 = num * 2f;
			Rect val = default(Rect);
			((Rect)(ref val))._002Ector(((Rect)(ref rect)).x + num, ((Rect)(ref rect)).y + num, ((Rect)(ref rect)).width - num2, ((Rect)(ref rect)).height - num2);
			Rect val2 = default(Rect);
			((Rect)(ref val2))._002Ector(((Rect)(ref rect)).x + num, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width - num2, num);
			Rect val3 = default(Rect);
			((Rect)(ref val3))._002Ector(((Rect)(ref rect)).x + num, ((Rect)(ref rect)).yMax - num, ((Rect)(ref rect)).width - num2, num);
			Rect val4 = default(Rect);
			((Rect)(ref val4))._002Ector(((Rect)(ref rect)).x, ((Rect)(ref rect)).y + num, num, ((Rect)(ref rect)).height - num2);
			Rect val5 = default(Rect);
			((Rect)(ref val5))._002Ector(((Rect)(ref rect)).xMax - num, ((Rect)(ref rect)).y + num, num, ((Rect)(ref rect)).height - num2);
			Rect val6 = new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, num, num);
			Rect val7 = default(Rect);
			((Rect)(ref val7))._002Ector(((Rect)(ref rect)).xMax - num, ((Rect)(ref rect)).y, num, num);
			Rect val8 = default(Rect);
			((Rect)(ref val8))._002Ector(((Rect)(ref rect)).x, ((Rect)(ref rect)).yMax - num, num, num);
			Rect val9 = default(Rect);
			((Rect)(ref val9))._002Ector(((Rect)(ref rect)).xMax - num, ((Rect)(ref rect)).yMax - num, num, num);
			GUI.color = fill;
			GUI.DrawTexture(val, (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(val2, (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(val3, (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(val4, (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(val5, (Texture)(object)Texture2D.whiteTexture);
			GUI.BeginGroup(val6);
			GUI.DrawTexture(new Rect(0f, 0f, num2, num2), (Texture)(object)uiCircleTexture);
			GUI.EndGroup();
			GUI.BeginGroup(val7);
			GUI.DrawTexture(new Rect(0f - num, 0f, num2, num2), (Texture)(object)uiCircleTexture);
			GUI.EndGroup();
			GUI.BeginGroup(val8);
			GUI.DrawTexture(new Rect(0f, 0f - num, num2, num2), (Texture)(object)uiCircleTexture);
			GUI.EndGroup();
			GUI.BeginGroup(val9);
			GUI.DrawTexture(new Rect(0f - num, 0f - num, num2, num2), (Texture)(object)uiCircleTexture);
			GUI.EndGroup();
			GUI.color = Color.white;
		}
		if (borderWidth > 0f)
		{
			GUI.color = (Color)((border.a > 0f) ? border : new Color(1f, 1f, 1f, 0.12f));
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width, borderWidth), (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).yMax - borderWidth, ((Rect)(ref rect)).width, borderWidth), (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, borderWidth, ((Rect)(ref rect)).height), (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).xMax - borderWidth, ((Rect)(ref rect)).y, borderWidth, ((Rect)(ref rect)).height), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
			if (topAccent.a > 0f)
			{
				GUI.color = topAccent;
				GUI.DrawTexture(new Rect(((Rect)(ref rect)).x + 1f, ((Rect)(ref rect)).y + 1f, ((Rect)(ref rect)).width - 2f, 1.5f), (Texture)(object)Texture2D.whiteTexture);
				GUI.color = Color.white;
			}
		}
	}

	private float GetSelectedTabEstimatedHeight()
	{
		return GetSelectedTabCalculatedHeight();
	}

	private float GetSelectedTabCalculatedHeight()
	{
		if (selectedTab == 0)
		{
			return CalculateSelfTabHeight();
		}
		if (selectedTab == 2)
		{
			return CalculateAutoFarmTabHeight();
		}
		if (selectedTab == 3)
		{
			return CalculateFeaturesTabHeight();
		}
		if (selectedTab == 4)
		{
			return CalculateRadarTabHeight();
		}
		if (selectedTab == 5)
		{
			return CalculateTeleportTabHeight();
		}
		if (selectedTab == 6)
		{
			return CalculateBulkSelectorTabHeight();
		}
		if (selectedTab == 7)
		{
			return CalculateSettingsTabHeight();
		}
		return 740f;
	}

	private float CalculateSelfTabHeight()
	{
		int num = 25;
		if (selfSubTab == 0)
		{
			num += 30;
			num += 52;
			num += 52;
			num += 26;
			num += 52;
			return (float)num + 160f;
		}
		if (selfSubTab == 1)
		{
			num += 26;
			num += 36;
			return (float)num + 50f;
		}
		return (float)num + 50f;
	}

	private float CalculateAutoFarmTabHeight()
	{
		if (autoFarmSubTab == 1)
		{
			return CalculateTreeFarmTabHeight();
		}
		if (autoFarmSubTab == 2)
		{
			return CalculateNewSubTabHeight();
		}
		if (autoFarmSubTab == 3)
		{
			return 380f;
		}
		return 780f;
	}

	private float CalculateTreeFarmTabHeight()
	{
		return 1500f;
	}

	private float CalculateNewSubTabHeight()
	{
		return 780f;
	}

	private float CalculateFeaturesTabHeight()
	{
		return 760f;
	}

	private float CalculateRadarTabHeight()
	{
		return 900f;
	}

	private float CalculateTeleportTabHeight()
	{
		if (teleportSubTab == 0)
		{
			return 620f;
		}
		if (teleportSubTab == 1)
		{
			return 80f + (float)animalCareLocations.Length * 45f;
		}
		if (teleportSubTab == 2)
		{
			return 80f + (float)npcLocations.Count * 45f;
		}
		if (teleportSubTab == 3)
		{
			return 80f + (float)fastTravelLocations.Count * 45f;
		}
		if (teleportSubTab == 4)
		{
			return 80f + (float)eventLocations.Count * 45f;
		}
		if (teleportSubTab == 5)
		{
			return 80f + (float)houseLocations.Length * 45f;
		}
		if (teleportSubTab == 6)
		{
			return 180f + (float)customTeleportList.Count * 38f;
		}
		return 420f;
	}

	private float CalculateBulkSelectorTabHeight()
	{
		return 780f;
	}

	private float CalculateSettingsTabHeight()
	{
		if (settingsSubTab == 2)
		{
			if (!uiThemePickerOpen)
			{
				return 860f;
			}
			return 1180f;
		}
		return 860f;
	}

	private void DrawSidebarTabButton(Rect rect, string label, int tabIndex)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = selectedTab == tabIndex;
		Color val = default(Color);
		((Color)(ref val))._002Ector(uiAccentR, uiAccentG, uiAccentB);
		Color fill = (flag ? new Color(val.r * 0.18f, val.g * 0.12f, val.b * 0.22f, 0.95f) : new Color(0f, 0f, 0f, 0f));
		if (flag)
		{
			DrawRoundedPanel(rect, 18f, fill, Color.clear, 0f, Color.clear);
		}
		else
		{
			GUI.color = new Color(1f, 1f, 1f, 0.04f);
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).yMax - 1f, ((Rect)(ref rect)).width, 1f), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
		}
		if (flag)
		{
			EnsureUiPrimitiveTextures();
			GUI.color = new Color(val.r, val.g, val.b, 0.95f);
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).xMax - 20f, ((Rect)(ref rect)).center.y - 5f, 10f, 10f), (Texture)(object)uiCircleTexture);
			GUI.color = Color.white;
		}
		GUIStyle val2 = new GUIStyle(GUI.skin.label);
		val2.alignment = (TextAnchor)3;
		val2.fontStyle = (FontStyle)1;
		val2.fontSize = 12;
		val2.normal.textColor = (flag ? new Color(uiTextR, uiTextG, uiTextB) : new Color(uiMainTabTextR, uiMainTabTextG, uiMainTabTextB, 0.62f));
		GUI.Label(new Rect(((Rect)(ref rect)).x + 18f, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width - 42f, ((Rect)(ref rect)).height), label, val2);
		if (GUI.Button(rect, "", GUIStyle.none) && selectedTab != tabIndex)
		{
			selectedTab = tabIndex;
			tabScrollPos = Vector2.zero;
		}
	}

	private void DrawExentriSectionPanel(Rect rect, Color accent, Color fill, Color softLine)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		DrawRoundedPanel(rect, 10f, fill, softLine, 1f, Color.clear);
		GUI.color = new Color(accent.r, accent.g, accent.b, 0.9f);
		GUI.DrawTexture(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width, 1.5f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
	}

	private bool DrawPrimaryActionButton(Rect rect, string label)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GUI.Button(rect, label, themePrimaryButtonStyle ?? GUI.skin.button);
	}

	public bool UI_DrawPrimaryActionButton(Rect rect, string label)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return DrawPrimaryActionButton(rect, label);
	}

	private bool DrawDangerActionButton(Rect rect, string label)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GUI.Button(rect, label, themeDangerButtonStyle ?? GUI.skin.button);
	}

	private bool DrawSwitchToggle(Rect rect, bool value, string label)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = 14;
		val.fontStyle = (FontStyle)0;
		val.alignment = (TextAnchor)3;
		val.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
		GUI.Label(new Rect(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width - 60f, ((Rect)(ref rect)).height), label, val);
		EnsureUiPrimitiveTextures();
		Rect val2 = default(Rect);
		((Rect)(ref val2))._002Ector(((Rect)(ref rect)).xMax - 46f, ((Rect)(ref rect)).y + Mathf.Max(0f, (((Rect)(ref rect)).height - 20f) * 0.5f), 40f, 20f);
		Rect rect2 = default(Rect);
		((Rect)(ref rect2))._002Ector(((Rect)(ref val2)).x, ((Rect)(ref val2)).y + 1f, ((Rect)(ref val2)).width, 18f);
		Color val3 = default(Color);
		((Color)(ref val3))._002Ector(uiAccentR, uiAccentG, uiAccentB, 0.98f);
		Color val4 = default(Color);
		((Color)(ref val4))._002Ector(0.16f, 0.16f, 0.22f, 0.98f);
		Color val5 = default(Color);
		((Color)(ref val5))._002Ector(val3.r * 0.92f, val3.g * 0.72f, val3.b, 1f);
		if (value)
		{
			Rect rect3 = default(Rect);
			((Rect)(ref rect3))._002Ector(((Rect)(ref rect2)).x - 2f, ((Rect)(ref rect2)).y - 2f, ((Rect)(ref rect2)).width + 4f, ((Rect)(ref rect2)).height + 4f);
			DrawCapsule(rect3, new Color(val3.r, val3.g, val3.b, 0.28f));
		}
		DrawCapsule(rect2, value ? val5 : val4);
		float num = 14f;
		float num2 = (value ? (((Rect)(ref rect2)).xMax - num - 2f) : (((Rect)(ref rect2)).x + 2f));
		Rect val6 = new Rect(num2, ((Rect)(ref rect2)).y + (((Rect)(ref rect2)).height - num) * 0.5f, num, num);
		GUI.color = (value ? new Color(0.96f, 0.97f, 1f, 1f) : new Color(0.68f, 0.7f, 0.78f, 1f));
		GUI.DrawTexture(val6, (Texture)(object)uiCircleTexture);
		GUI.color = Color.white;
		Event current = Event.current;
		if (current != null && (int)current.type == 0 && current.button == 0 && ((Rect)(ref rect)).Contains(current.mousePosition))
		{
			value = !value;
			current.Use();
		}
		return value;
	}

	private float DrawAccentSlider(Rect rect, float value, float min, float max)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Event current = Event.current;
		if (current != null && current.button == 0 && ((int)current.type == 0 || (int)current.type == 3) && ((Rect)(ref rect)).Contains(current.mousePosition))
		{
			float num = Mathf.Clamp01((current.mousePosition.x - ((Rect)(ref rect)).x) / Mathf.Max(1f, ((Rect)(ref rect)).width));
			value = Mathf.Lerp(min, max, num);
			current.Use();
		}
		float num2 = Mathf.InverseLerp(min, max, value);
		float num3 = ((Rect)(ref rect)).y + ((Rect)(ref rect)).height * 0.5f - 2.5f;
		Rect rect2 = default(Rect);
		((Rect)(ref rect2))._002Ector(((Rect)(ref rect)).x, num3, ((Rect)(ref rect)).width, 5f);
		Rect rect3 = default(Rect);
		((Rect)(ref rect3))._002Ector(((Rect)(ref rect)).x, num3, Mathf.Max(5f, ((Rect)(ref rect)).width * num2), 5f);
		float num4 = Mathf.Clamp(((Rect)(ref rect)).x + ((Rect)(ref rect)).width * num2, ((Rect)(ref rect)).x + 6f, ((Rect)(ref rect)).xMax - 6f);
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(num4 - 8f, ((Rect)(ref rect)).y + ((Rect)(ref rect)).height * 0.5f - 8f, 16f, 16f);
		Rect val2 = new Rect(num4 - 6f, ((Rect)(ref rect)).y + ((Rect)(ref rect)).height * 0.5f - 6f, 12f, 12f);
		DrawCapsule(rect2, new Color(0.18f, 0.19f, 0.24f, 0.92f));
		DrawCapsule(rect3, new Color(uiAccentR, uiAccentG, uiAccentB, 0.94f));
		GUI.color = new Color(uiAccentR, uiAccentG, uiAccentB, 0.28f);
		GUI.DrawTexture(val, (Texture)(object)uiCircleTexture);
		GUI.color = new Color(0.95f, 0.97f, 1f, 1f);
		GUI.DrawTexture(val2, (Texture)(object)uiCircleTexture);
		GUI.color = Color.white;
		return Mathf.Clamp(value, min, max);
	}

	public float UI_DrawAccentSlider(Rect rect, float value, float min, float max)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return DrawAccentSlider(rect, value, min, max);
	}

	public bool UI_DrawSwitchToggle(Rect rect, bool value, string label)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return DrawSwitchToggle(rect, value, label);
	}

	public List<Vector3> GetTrackedInsectPositions()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		foreach (KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			if ((Object)(object)trackedObjectMarker.Value != (Object)null)
			{
				try
				{
					list.Add(trackedObjectMarker.Value.transform.position);
				}
				catch
				{
				}
			}
		}
		return list;
	}

	public void UI_SaveKeybinds(bool showNotification = false)
	{
		try
		{
			SaveKeybinds(showNotification);
		}
		catch
		{
		}
	}

	public void TeleportToLocationWithOffset(Vector3 targetPos, float offset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		GameObject player = GetPlayer();
		Vector3 targetPos2 = targetPos;
		if ((Object)(object)player != (Object)null)
		{
			Vector3 forward = player.transform.forward;
			targetPos2 = targetPos - forward * offset;
		}
		TeleportToLocation(targetPos2);
	}

	public GameObject GetPlayerObject()
	{
		return GetPlayer();
	}

	public void UI_DirectClickInteractButton()
	{
		DirectClickInteractButton();
	}

	public float GetResourceAutoRepairPauseSeconds()
	{
		return resourceAutoRepairPauseSeconds;
	}

	public void SetResourceAutoRepairPauseSeconds(float seconds)
	{
		resourceAutoRepairPauseSeconds = seconds;
	}

	public bool IsResourceRepairPaused()
	{
		return Time.time < resourceRepairPauseUntil;
	}

	public void StartRepairPublic()
	{
		try
		{
			StartRepair();
		}
		catch
		{
		}
	}

	public void StartAutoEatPublic()
	{
		try
		{
			StartAutoEat();
		}
		catch
		{
		}
	}

	private void EnsureUiPrimitiveTextures()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)uiCircleTexture != (Object)null)
		{
			return;
		}
		int num = 32;
		Texture2D val = new Texture2D(num, num, (TextureFormat)4, false);
		((Object)val).hideFlags = (HideFlags)32;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		float num2 = ((float)num - 1f) * 0.5f;
		Vector2 val2 = default(Vector2);
		((Vector2)(ref val2))._002Ector(num2, num2);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				float num3 = ((Vector2.Distance(new Vector2((float)j, (float)i), val2) <= num2) ? 1f : 0f);
				val.SetPixel(j, i, new Color(1f, 1f, 1f, num3));
			}
		}
		val.Apply();
		uiCircleTexture = val;
		themeTextures.Add(val);
	}

	private void DrawCapsule(Rect rect, Color color)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		EnsureUiPrimitiveTextures();
		float num = ((Rect)(ref rect)).height * 0.5f;
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(((Rect)(ref rect)).x + num, ((Rect)(ref rect)).y, ((Rect)(ref rect)).width - 2f * num, ((Rect)(ref rect)).height);
		Rect val2 = default(Rect);
		((Rect)(ref val2))._002Ector(((Rect)(ref rect)).x, ((Rect)(ref rect)).y, ((Rect)(ref rect)).height, ((Rect)(ref rect)).height);
		Rect val3 = new Rect(((Rect)(ref rect)).xMax - ((Rect)(ref rect)).height, ((Rect)(ref rect)).y, ((Rect)(ref rect)).height, ((Rect)(ref rect)).height);
		GUI.color = color;
		GUI.DrawTexture(val, (Texture)(object)Texture2D.whiteTexture);
		GUI.DrawTexture(val2, (Texture)(object)uiCircleTexture);
		GUI.DrawTexture(val3, (Texture)(object)uiCircleTexture);
		GUI.color = Color.white;
	}

	private string GetSelectedTabHeader()
	{
		if (selectedTab == 0)
		{
			return "Self";
		}
		if (selectedTab == 2)
		{
			return "Resource Gathering";
		}
		if (selectedTab == 3)
		{
			return "Features";
		}
		if (selectedTab == 4)
		{
			return "Radar";
		}
		if (selectedTab == 5)
		{
			return "Teleport";
		}
		if (selectedTab == 6)
		{
			return "Items Selector";
		}
		if (selectedTab == 7)
		{
			return "Settings";
		}
		return "Unknown";
	}

	private void DrawQuickStatusPanel(Rect panelRect)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle title = new GUIStyle(GUI.skin.label);
		title.fontSize = 14;
		title.fontStyle = (FontStyle)1;
		title.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
		GUIStyle value = new GUIStyle(GUI.skin.label);
		value.fontSize = 13;
		value.normal.textColor = new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB);
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = 12;
		val.fontStyle = (FontStyle)2;
		val.normal.textColor = new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB, 0.55f);
		float x = ((Rect)(ref panelRect)).x + 14f;
		float w = ((Rect)(ref panelRect)).width - 28f;
		float y = ((Rect)(ref panelRect)).y + 46f;
		bool anyActive = false;
		if (isRadarActive)
		{
			Row("Radar", "Active");
		}
		if (autoFarmActive)
		{
			Row("Auto Farm", "Running");
		}
		if (autoCookEnabled)
		{
			Row("Auto Cook", "Running");
		}
		if (gameSpeed != 1f)
		{
			Row("Speed", $"{gameSpeed:F1}x");
		}
		if (noclipEnabled)
		{
			Row("Noclip", "Active");
		}
		if (bypassOverlapEnabled)
		{
			Row("Bypass Overlap", "Active");
		}
		if (birdVacuumEnabled)
		{
			Row("Bird Vacuum", "Active");
		}
		if (autoSnowEnabled)
		{
			Row("Auto Snow", "Active");
		}
		if (autoJoinFriendEnabled)
		{
			Row("Auto Join Friend", "Active");
		}
		if (InsectFarm.IsEnabled)
		{
			Row("Insect Farm", "Running");
		}
		bool flag = autoFishFarm != null && autoFishFarm.farmEnabled;
		bool flag2 = autoFishLogic != null && autoFishLogic.autoFishEnabled;
		if (flag || flag2)
		{
			GUI.Label(new Rect(x, y, w, 22f), "Fish Farm", title);
			y += 19f;
			if (flag)
			{
				GUI.Label(new Rect(x, y, w, 20f), autoFishFarm.GetFarmStatusString(), value);
				y += 18f;
			}
			if (flag2)
			{
				GUI.Label(new Rect(x, y, w, 20f), autoFishLogic.GetStatusString(), value);
				y += 18f;
				GUI.Label(new Rect(x, y, w, 20f), "Target: " + autoFishLogic.GetTargetInfo(), value);
				y += 18f;
				GUI.Label(new Rect(x, y, w, 20f), "Caught: " + autoFishLogic.fishCaughtCount, value);
				y += 18f;
			}
			y += 8f;
			anyActive = true;
		}
		if (!anyActive)
		{
			GUI.Label(new Rect(x, y, w, 24f), "No active features", val);
		}
		void Row(string label, string detail)
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			GUI.Label(new Rect(x, y, w, 22f), label, title);
			y += 19f;
			GUI.Label(new Rect(x, y, w, 20f), detail, value);
			y += 26f;
			anyActive = true;
		}
	}

	private void DrawQuickSettingsPanel(Rect panelRect)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = 13;
		val.fontStyle = (FontStyle)1;
		val.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
		GUIStyle val2 = new GUIStyle(GUI.skin.label);
		val2.fontSize = 12;
		val2.normal.textColor = new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB, 0.92f);
		float num = ((Rect)(ref panelRect)).x + 14f;
		float num2 = ((Rect)(ref panelRect)).y + 42f;
		float num3 = ((Rect)(ref panelRect)).width - 28f;
		GUI.Label(new Rect(num, num2, num3, 20f), "Keybind", val);
		GUI.Label(new Rect(num, num2 + 20f, num3, 20f), ((object)System.Runtime.CompilerServices.Unsafe.As<KeyCode, KeyCode>(ref keyToggleMenu)/*cast due to .constrained prefix*/).ToString(), val2);
		num2 += 50f;
		GUI.Label(new Rect(num, num2, num3, 20f), "Accent Color", val);
		Rect val3 = new Rect(((Rect)(ref panelRect)).xMax - 34f, num2 + 2f, 18f, 18f);
		GUI.color = new Color(uiAccentR, uiAccentG, uiAccentB, 1f);
		GUI.DrawTexture(val3, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		num2 += 30f;
		GUI.Label(new Rect(num, num2, num3, 18f), $"Slider Integer   {Mathf.RoundToInt(gameSpeed * 10f):D2}", val2);
		DrawAccentSlider(new Rect(num, num2 + 16f, num3, 18f), gameSpeed, 1f, 10f);
		num2 += 44f;
		GUI.Label(new Rect(num, num2, num3, 18f), $"Slider Float   {uiContentAlpha:F3}", val2);
		DrawAccentSlider(new Rect(num, num2 + 16f, num3, 18f), uiContentAlpha, 0.15f, 1f);
	}

	private void DrawStatusOverlay(Rect panelRect)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			fontSize = 15,
			fontStyle = (FontStyle)1,
			wordWrap = false
		};
		GUIStyle val2 = new GUIStyle(GUI.skin.label)
		{
			fontSize = 13,
			fontStyle = (FontStyle)1,
			wordWrap = false
		};
		GUIStyle val3 = new GUIStyle(GUI.skin.label)
		{
			fontSize = 13,
			wordWrap = true
		};
		GUIStyle val4 = new GUIStyle(GUI.skin.label)
		{
			fontSize = 12,
			wordWrap = true
		};
		val.normal.textColor = Color.white;
		val2.normal.textColor = Color.white;
		val3.normal.textColor = new Color(0.95f, 0.95f, 0.98f, 0.98f);
		val4.normal.textColor = new Color(0.9f, 0.9f, 0.95f, 0.95f);
		float x = ((Rect)(ref panelRect)).x;
		float y = ((Rect)(ref panelRect)).y;
		float width = ((Rect)(ref panelRect)).width;
		float leftW = Mathf.Floor(width * 0.48f);
		float num = 8f;
		float rightW = width - leftW - num;
		float xLeft = x;
		float xRight = x + leftW + num;
		val.alignment = (TextAnchor)4;
		float num2 = val.CalcHeight(new GUIContent("Status"), width);
		GUI.color = new Color(0f, 0f, 0f, 0.55f);
		GUI.Label(new Rect(x + 1f, y + 1f, width, num2), "Status Overlay", val);
		GUI.color = Color.white;
		GUI.Label(new Rect(x, y, width, num2), "Status Overlay", val);
		float yLeft;
		float yRight = (yLeft = y + (num2 + 8f));
		Action<string, string, GUIStyle, GUIStyle> obj = delegate(string t, string v, GUIStyle tStyle, GUIStyle vStyle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected O, but got Unknown
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			float num7 = tStyle.CalcHeight(new GUIContent(t), leftW);
			GUI.color = new Color(0f, 0f, 0f, 0.48f);
			GUI.Label(new Rect(xLeft + 1f, yLeft + 1f, leftW, num7), t, tStyle);
			GUI.color = Color.white;
			GUI.Label(new Rect(xLeft, yLeft, leftW, num7), t, tStyle);
			yLeft += num7 + 4f;
			float num8 = vStyle.CalcHeight(new GUIContent(v), leftW);
			GUI.color = new Color(0f, 0f, 0f, 0.36f);
			GUI.Label(new Rect(xLeft + 1f, yLeft + 1f, leftW, num8), v, vStyle);
			GUI.color = Color.white;
			GUI.Label(new Rect(xLeft, yLeft, leftW, num8), v, vStyle);
			yLeft += num8 + 8f;
		};
		obj("Tab", GetSelectedTabHeader(), val2, val3);
		obj("Radar", isRadarActive ? "Enabled" : "Disabled", val2, val3);
		obj("Auto Farm", autoFarmActive ? "Running" : "Idle", val2, val3);
		obj("Auto Cook", autoCookEnabled ? "Running" : "Idle", val2, val3);
		obj("Speed", $"{gameSpeed:F1}x", val2, val3);
		float num3 = x + width * 0.5f - 1f;
		float num4 = ((Rect)(ref panelRect)).y + num2 + 8f;
		float num5 = ((Rect)(ref panelRect)).height - num2 - 20f;
		if (num5 > 8f)
		{
			GUI.color = new Color(uiAccentR, uiAccentG, uiAccentB, 0.65f);
			GUI.DrawTexture(new Rect(num3, num4, 2f, num5), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
		}
		float num6 = 30f;
		float xRightPad = xRight + num6;
		float rightWPad = Mathf.Max(40f, rightW - num6 - 4f);
		string arg = ((autoFishFarm == null) ? "N/A" : (autoFishFarm.farmEnabled ? "Running" : "Idle"));
		Action<string, string, GUIStyle, GUIStyle> action = delegate(string t, string v, GUIStyle tStyle, GUIStyle vStyle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected O, but got Unknown
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			float num7 = tStyle.CalcHeight(new GUIContent(t), rightWPad);
			GUI.color = new Color(0f, 0f, 0f, 0.48f);
			GUI.Label(new Rect(xRightPad + 1f, yRight + 1f, rightWPad, num7), t, tStyle);
			GUI.color = Color.white;
			GUI.Label(new Rect(xRightPad, yRight, rightWPad, num7), t, tStyle);
			yRight += num7 + 4f;
			float num8 = vStyle.CalcHeight(new GUIContent(v), rightWPad);
			GUI.color = new Color(0f, 0f, 0f, 0.36f);
			GUI.Label(new Rect(xRightPad + 1f, yRight + 1f, rightWPad, num8), v, vStyle);
			GUI.color = Color.white;
			GUI.Label(new Rect(xRightPad, yRight, rightWPad, num8), v, vStyle);
			yRight += num8 + 8f;
		};
		action("Fish Farm", arg, val2, val3);
		if (autoFishFarm != null)
		{
			action("Farm Status", autoFishFarm.GetFarmStatusString(), val4, val4);
		}
		if (autoFishLogic != null)
		{
			action("Fish Status", autoFishLogic.GetStatusString(), val4, val4);
			action("Target", autoFishLogic.GetTargetInfo(), val4, val4);
			action("Caught", autoFishLogic.fishCaughtCount.ToString(), val4, val4);
		}
		GUI.color = Color.white;
	}

	private void AddMenuNotification(string message, Color color, float duration = 5f)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (notificationsEnabled)
		{
			menuNotifications.Add(new MenuNotification
			{
				Message = message,
				Color = color,
				CreatedAt = Time.unscaledTime,
				ExpireAt = Time.unscaledTime + duration,
				Duration = Mathf.Max(0.1f, duration)
			});
			if (menuNotifications.Count > 6)
			{
				menuNotifications.RemoveAt(0);
			}
		}
	}

	public void UI_AddMenuNotification(string message, Color color, float duration = 5f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AddMenuNotification(message, color, duration);
	}

	private void DrawMenuNotifications(Rect area)
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		if (!notificationsEnabled)
		{
			return;
		}
		float now = Time.unscaledTime;
		menuNotifications.RemoveAll((MenuNotification n) => n == null || n.ExpireAt <= now);
		if (menuNotifications.Count == 0)
		{
			return;
		}
		float num = ((Rect)(ref area)).y;
		int num2 = menuNotifications.Count - 1;
		Rect val = default(Rect);
		Rect val2 = default(Rect);
		Rect val3 = default(Rect);
		Rect val5 = default(Rect);
		Color color3 = default(Color);
		Color color4 = default(Color);
		Color color5 = default(Color);
		while (num2 >= 0)
		{
			MenuNotification menuNotification = menuNotifications[num2];
			float num3 = Mathf.Clamp01((menuNotification.ExpireAt - now) / menuNotification.Duration);
			float num4 = Mathf.Clamp01((now - menuNotification.CreatedAt) / 0.12f);
			float num5 = Mathf.Clamp01((menuNotification.ExpireAt - now) / 0.18f);
			float num6 = Mathf.Min(num4, num5);
			float num7 = Mathf.Lerp(0f, 1f, num6);
			float num8 = (1f - num6) * 18f;
			((Rect)(ref val))._002Ector(((Rect)(ref area)).x + num8, num, ((Rect)(ref area)).width, 42f);
			((Rect)(ref val2))._002Ector(((Rect)(ref val)).x + 2f, ((Rect)(ref val)).y + 3f, ((Rect)(ref val)).width, ((Rect)(ref val)).height);
			((Rect)(ref val3))._002Ector(((Rect)(ref val)).x, ((Rect)(ref val)).y, 4f, ((Rect)(ref val)).height);
			Rect val4 = new Rect(((Rect)(ref val)).x + 16f, ((Rect)(ref val)).y + 4f, ((Rect)(ref val)).width - 22f, 24f);
			((Rect)(ref val5))._002Ector(((Rect)(ref val)).x + 10f, ((Rect)(ref val)).y + ((Rect)(ref val)).height - 8f, ((Rect)(ref val)).width - 20f, 3f);
			Rect val6 = new Rect(((Rect)(ref val5)).x, ((Rect)(ref val5)).y, ((Rect)(ref val5)).width * num3, ((Rect)(ref val5)).height);
			Color color = new Color(0.04f, 0.06f, 0.09f, 0.93f * num7);
			Color color2 = new Color(0f, 0f, 0f, 0.32f * num7);
			((Color)(ref color3))._002Ector(menuNotification.Color.r, menuNotification.Color.g, menuNotification.Color.b, 0.95f * num7);
			((Color)(ref color4))._002Ector(0.2f, 0.24f, 0.32f, 0.6f * num7);
			((Color)(ref color5))._002Ector(menuNotification.Color.r, menuNotification.Color.g, menuNotification.Color.b, 0.95f * num7);
			GUI.color = color2;
			GUI.DrawTexture(val2, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = color;
			GUI.DrawTexture(val, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = color3;
			GUI.DrawTexture(val3, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = color4;
			GUI.DrawTexture(val5, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = color5;
			GUI.DrawTexture(val6, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUIStyle val7 = new GUIStyle(GUI.skin.label);
			val7.fontSize = 12;
			val7.fontStyle = (FontStyle)1;
			val7.alignment = (TextAnchor)3;
			val7.normal.textColor = new Color(0.94f, 0.96f, 1f, num7);
			GUI.Label(val4, menuNotification.Message, val7);
			EnsureUiPrimitiveTextures();
			GUI.color = color3;
			GUI.DrawTexture(new Rect(((Rect)(ref val)).x + 8f, ((Rect)(ref val)).y + 16f, 6f, 6f), (Texture)(object)uiCircleTexture);
			GUI.color = Color.white;
			num += 48f;
			if (!(num > ((Rect)(ref area)).yMax - 48f))
			{
				num2--;
				continue;
			}
			break;
		}
	}

	private void UpdateGameUiClickBlockState()
	{
		bool flag = showMenu && blockGameUiWhenMenuOpen && !autoBuyEnabled;
		if (flag && !eventSystemBlockedByMenu)
		{
			EventSystem current = EventSystem.current;
			if ((Object)(object)current != (Object)null)
			{
				blockedEventSystem = current;
				eventSystemPrevEnabled = ((Behaviour)current).enabled;
				current.SetSelectedGameObject((GameObject)null);
				((Behaviour)current).enabled = false;
				eventSystemBlockedByMenu = true;
			}
		}
		else if (!flag && eventSystemBlockedByMenu)
		{
			EventSystem val = (((Object)(object)blockedEventSystem != (Object)null) ? blockedEventSystem : EventSystem.current);
			if ((Object)(object)val != (Object)null)
			{
				((Behaviour)val).enabled = eventSystemPrevEnabled;
				val.SetSelectedGameObject((GameObject)null);
				val.sendNavigationEvents = true;
			}
			eventSystemBlockedByMenu = false;
			blockedEventSystem = null;
		}
	}

	public static bool ShouldBlockGameplayInput()
	{
		HeartopiaComplete instance = Instance;
		if (instance != null)
		{
			if (!instance.showMenu || !instance.blockGameUiWhenMenuOpen)
			{
				return Time.unscaledTime < instance.blockInputReleaseUntil;
			}
			return true;
		}
		return false;
	}

	public static bool IsMenuToggleKey(KeyCode key)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		HeartopiaComplete instance = Instance;
		if (instance != null && (int)key != 0)
		{
			return key == instance.keyToggleMenu;
		}
		return false;
	}

	public static bool IsMenuToggleKeyName(string keyName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		HeartopiaComplete instance = Instance;
		if (instance == null || string.IsNullOrEmpty(keyName) || (int)instance.keyToggleMenu == 0)
		{
			return false;
		}
		return string.Equals(keyName.Trim(), ((object)System.Runtime.CompilerServices.Unsafe.As<KeyCode, KeyCode>(ref instance.keyToggleMenu)/*cast due to .constrained prefix*/).ToString(), StringComparison.OrdinalIgnoreCase);
	}

	private List<(string label, Func<bool> isActive, Action setActive)> GetActiveTopSubTabs()
	{
		List<(string, Func<bool>, Action)> list = new List<(string, Func<bool>, Action)>();
		if (selectedTab == 0)
		{
			list.Add(("Main", () => selfSubTab == 0, delegate
			{
				SetSelfSubTab(0);
			}));
			list.Add(("Building", () => selfSubTab == 1, delegate
			{
				SetSelfSubTab(1);
			}));
		}
		else if (selectedTab == 2)
		{
			list.Add(("Foraging", () => autoFarmSubTab == 0, delegate
			{
				SetAutoFarmSubTab(0);
			}));
			list.Add(("Chop & Mine", () => autoFarmSubTab == 1, delegate
			{
				SetAutoFarmSubTab(1);
			}));
			list.Add(("Fishing", () => autoFarmSubTab == 2, delegate
			{
				SetAutoFarmSubTab(2);
			}));
			list.Add(("Insects", () => autoFarmSubTab == 3, delegate
			{
				SetAutoFarmSubTab(3);
			}));
		}
		else if (selectedTab == 3)
		{
			list.Add(("Main", () => automationSubTab == 0, delegate
			{
				SetAutomationSubTab(0);
			}));
			list.Add(("Food & Repair", () => automationSubTab == 1, delegate
			{
				SetAutomationSubTab(1);
			}));
			list.Add(("Snow Sculpting", () => automationSubTab == 2, delegate
			{
				SetAutomationSubTab(2);
			}));
			list.Add(("Auto Buy", () => automationSubTab == 3, delegate
			{
				SetAutomationSubTab(3);
			}));
			list.Add(("Auto Cook", () => automationSubTab == 4, delegate
			{
				SetAutomationSubTab(4);
			}));
		}
		else if (selectedTab == 4)
		{
			list.Add(("Main", () => radarSubTab == 0, delegate
			{
				SetRadarSubTab(0);
			}));
			list.Add(("Settings", () => radarSubTab == 1, delegate
			{
				SetRadarSubTab(1);
			}));
		}
		else if (selectedTab == 5)
		{
			list.Add(("Home", () => teleportSubTab == 0, delegate
			{
				SetTeleportSubTab(0);
			}));
			list.Add(("Animal Care", () => teleportSubTab == 1, delegate
			{
				SetTeleportSubTab(1);
			}));
			list.Add(("NPCs", () => teleportSubTab == 2, delegate
			{
				SetTeleportSubTab(2);
			}));
			list.Add(("Locations", () => teleportSubTab == 3, delegate
			{
				SetTeleportSubTab(3);
			}));
			list.Add(("Events", () => teleportSubTab == 4, delegate
			{
				SetTeleportSubTab(4);
			}));
			list.Add(("House", () => teleportSubTab == 5, delegate
			{
				SetTeleportSubTab(5);
			}));
			list.Add(("Custom", () => teleportSubTab == 6, delegate
			{
				SetTeleportSubTab(6);
			}));
			list.Add(("XYZ", () => teleportSubTab == 7, delegate
			{
				SetTeleportSubTab(7);
			}));
		}
		else if (selectedTab != 6 && selectedTab == 7)
		{
			list.Add(("Main", () => settingsSubTab == 0, delegate
			{
				SetSettingsSubTab(0);
			}));
			list.Add(("Keybinds", () => settingsSubTab == 1, delegate
			{
				SetSettingsSubTab(1);
			}));
			list.Add(("UI Theme", () => settingsSubTab == 2, delegate
			{
				SetSettingsSubTab(2);
			}));
		}
		return list;
	}

	private void SetTeleportSubTab(int subTab)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (teleportSubTab != subTab)
		{
			teleportSubTab = subTab;
			tabScrollPos = Vector2.zero;
			fastTravelScrollPosition = Vector2.zero;
		}
	}

	private void SetSettingsSubTab(int subTab)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (settingsSubTab != subTab)
		{
			settingsSubTab = subTab;
			tabScrollPos = Vector2.zero;
			if (subTab != 1)
			{
				keyBindingActive = "";
			}
			if (subTab == 2)
			{
				uiThemeHexInput = ColorToHex(GetUiThemeColorTargetValue(uiThemeColorTarget));
				uiThemePickerOpen = false;
			}
		}
	}

	private void SetAutomationSubTab(int subTab)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (automationSubTab != subTab)
		{
			automationSubTab = subTab;
			tabScrollPos = Vector2.zero;
		}
	}

	private void SetRadarSubTab(int subTab)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (radarSubTab != subTab)
		{
			radarSubTab = subTab;
			tabScrollPos = Vector2.zero;
		}
	}

	private void SetAutoFarmSubTab(int subTab)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (autoFarmSubTab != subTab)
		{
			autoFarmSubTab = subTab;
			tabScrollPos = Vector2.zero;
		}
	}

	private void SetSelfSubTab(int subTab)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (selfSubTab != subTab)
		{
			selfSubTab = subTab;
			tabScrollPos = Vector2.zero;
		}
	}

	private void EnsureBypassPatched()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		if (bypassOverlapPatched)
		{
			return;
		}
		Type type = (from a in AppDomain.CurrentDomain.GetAssemblies()
			select a.GetType("XDT.Physics.PhysicsManager") ?? a.GetType("Il2CppXDT.Physics.PhysicsManager")).FirstOrDefault((Type x) => x != null);
		if (!(type != null))
		{
			return;
		}
		try
		{
			bypassHarmony = new Harmony("HeartopiaMod.bypass");
			HarmonyMethod val = new HarmonyMethod(typeof(HeartopiaComplete).GetMethod("BypassPrefix", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
			string[] methods = new string[2] { "OverlapBoxNonAlloc", "OverlapSphereNonAlloc" };
			foreach (MethodInfo item in from x in type.GetMethods()
				where methods.Contains(x.Name)
				select x)
			{
				bypassHarmony.Patch((MethodBase)item, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			bypassOverlapPatched = true;
			MelonLogger.Msg("Bypass overlap patch applied.");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Bypass patch failed: " + ex.Message);
		}
	}

	private static bool BypassPrefix(ref int __result)
	{
		if (bypassOverlapEnabledStatic)
		{
			__result = 0;
			return false;
		}
		return true;
	}

	private void EnsureThemeStyles()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Expected O, but got Unknown
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Expected O, but got Unknown
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Expected O, but got Unknown
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Expected O, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Expected O, but got Unknown
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Expected O, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Expected O, but got Unknown
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Expected O, but got Unknown
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Expected O, but got Unknown
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Expected O, but got Unknown
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Expected O, but got Unknown
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Expected O, but got Unknown
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Expected O, but got Unknown
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Expected O, but got Unknown
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Expected O, but got Unknown
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Expected O, but got Unknown
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Expected O, but got Unknown
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Expected O, but got Unknown
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Expected O, but got Unknown
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Expected O, but got Unknown
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Expected O, but got Unknown
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Expected O, but got Unknown
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Expected O, but got Unknown
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Expected O, but got Unknown
		//IL_0b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Expected O, but got Unknown
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b82: Expected O, but got Unknown
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9f: Expected O, but got Unknown
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Expected O, but got Unknown
		//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		bool flag = themeWindowStyle == null || themePanelStyle == null || themeContentStyle == null || themeSidebarButtonStyle == null || themeSidebarButtonActiveStyle == null || themePrimaryButtonStyle == null || themeDangerButtonStyle == null || themeTopTabStyle == null || themeTopTabActiveStyle == null || (Object)(object)themeWindowStyle.normal.background == (Object)null || (Object)(object)themePanelStyle.normal.background == (Object)null || (Object)(object)themeContentStyle.normal.background == (Object)null;
		if ((!themeInitialized || flag) && !((Object)(object)GUI.skin == (Object)null))
		{
			InvalidateThemeCache();
			Color textColor = default(Color);
			((Color)(ref textColor))._002Ector(uiTextR, uiTextG, uiTextB);
			Color textColor2 = default(Color);
			((Color)(ref textColor2))._002Ector(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB, 0.82f);
			Color val = default(Color);
			((Color)(ref val))._002Ector(uiAccentR, uiAccentG, uiAccentB);
			Color textColor3 = default(Color);
			((Color)(ref textColor3))._002Ector(uiMainTabTextR, uiMainTabTextG, uiMainTabTextB);
			new Color(uiWindowR, uiWindowG, uiWindowB, uiWindowAlpha);
			Color color = default(Color);
			((Color)(ref color))._002Ector(uiPanelR, uiPanelG, uiPanelB, uiPanelAlpha);
			Color color2 = default(Color);
			((Color)(ref color2))._002Ector(uiContentR, uiContentG, uiContentB, uiContentAlpha);
			Texture2D background = MakeThemeTexture(new Color(0f, 0f, 0f, 0f));
			Texture2D background2 = MakeThemeTexture(color);
			Texture2D background3 = MakeThemeTexture(color2);
			float num = Mathf.Clamp(uiContentAlpha, 0.18f, 1f);
			Texture2D background4 = MakeThemeTexture(new Color(0.12f, 0.11f, 0.19f, num));
			Texture2D background5 = MakeThemeTexture(new Color(0.16f, 0.14f, 0.24f, Mathf.Min(1f, num + 0.08f)));
			Texture2D background6 = MakeThemeTexture(new Color(0.19f, 0.16f, 0.28f, num));
			Texture2D background7 = MakeThemeTexture(new Color(val.r * 0.35f, val.g * 0.18f, val.b * 0.45f, Mathf.Clamp(uiPanelAlpha, 0.2f, 1f)));
			Texture2D background8 = MakeThemeTexture(new Color(0.11f, 0.1f, 0.18f, Mathf.Clamp(uiPanelAlpha + 0.02f, 0.22f, 1f)));
			Texture2D background9 = MakeThemeTexture(new Color(val.r * 0.25f, val.g * 0.18f, val.b * 0.36f, Mathf.Clamp(uiPanelAlpha + 0.1f, 0.22f, 1f)));
			Texture2D background10 = MakeThemeTexture(new Color(Mathf.Lerp(0.12f, val.r, 0.45f), Mathf.Lerp(0.12f, val.g, 0.45f), Mathf.Lerp(0.16f, val.b, 0.45f), Mathf.Clamp(uiContentAlpha + 0.08f, 0.3f, 1f)));
			Texture2D background11 = MakeThemeTexture(new Color(Mathf.Lerp(0.16f, val.r, 0.62f), Mathf.Lerp(0.16f, val.g, 0.62f), Mathf.Lerp(0.2f, val.b, 0.62f), Mathf.Clamp(uiContentAlpha + 0.12f, 0.34f, 1f)));
			Texture2D background12 = MakeThemeTexture(new Color(0.4f, 0.12f, 0.2f, Mathf.Clamp(uiContentAlpha + 0.08f, 0.3f, 1f)));
			Texture2D background13 = MakeThemeTexture(new Color(0.52f, 0.16f, 0.26f, Mathf.Clamp(uiContentAlpha + 0.08f, 0.3f, 1f)));
			Texture2D background14 = MakeThemeTexture(new Color(0.08f, 0.09f, 0.1f, 1f));
			Texture2D background15 = MakeThemeTexture(val);
			Texture2D background16 = MakeThemeTexture(new Color(0.1f, 0.09f, 0.16f, Mathf.Clamp(uiPanelAlpha, 0.15f, 1f)));
			Texture2D background17 = MakeThemeTexture(new Color(0.12f, 0.1f, 0.18f, Mathf.Clamp(uiContentAlpha, 0.15f, 1f)));
			Texture2D background18 = MakeThemeTexture(val);
			themeWindowStyle = new GUIStyle(GUI.skin.box);
			themeWindowStyle.normal.background = background;
			themeWindowStyle.onNormal.background = background;
			themeWindowStyle.border = new RectOffset(0, 0, 0, 0);
			themeWindowStyle.padding = new RectOffset(0, 0, 0, 0);
			themeWindowStyle.margin = new RectOffset(0, 0, 0, 0);
			themeWindowStyle.normal.textColor = textColor;
			themeWindowStyle.alignment = (TextAnchor)1;
			themeWindowStyle.fontStyle = (FontStyle)1;
			themeWindowStyle.fontSize = 16;
			themePanelStyle = new GUIStyle(GUI.skin.box);
			themePanelStyle.normal.background = background2;
			themePanelStyle.onNormal.background = background2;
			themePanelStyle.border = new RectOffset(4, 4, 4, 4);
			themePanelStyle.padding = new RectOffset(8, 8, 8, 8);
			themePanelStyle.normal.textColor = textColor2;
			themeContentStyle = new GUIStyle(GUI.skin.box);
			themeContentStyle.normal.background = background3;
			themeContentStyle.onNormal.background = background3;
			themeContentStyle.border = new RectOffset(4, 4, 4, 4);
			themeContentStyle.padding = new RectOffset(8, 8, 8, 8);
			themeSidebarButtonStyle = new GUIStyle(GUI.skin.button);
			themeSidebarButtonStyle.fixedHeight = 42f;
			themeSidebarButtonStyle.margin = new RectOffset(2, 2, 4, 4);
			themeSidebarButtonStyle.fontSize = 14;
			themeSidebarButtonStyle.fontStyle = (FontStyle)1;
			themeSidebarButtonStyle.alignment = (TextAnchor)3;
			themeSidebarButtonStyle.padding = new RectOffset(16, 10, 4, 4);
			themeSidebarButtonStyle.normal.background = background4;
			themeSidebarButtonStyle.hover.background = background5;
			themeSidebarButtonStyle.active.background = background6;
			themeSidebarButtonStyle.normal.textColor = textColor3;
			themeSidebarButtonStyle.hover.textColor = textColor;
			themeSidebarButtonStyle.active.textColor = val;
			themeSidebarButtonActiveStyle = new GUIStyle(themeSidebarButtonStyle);
			themeSidebarButtonActiveStyle.normal.background = background7;
			themeSidebarButtonActiveStyle.hover.background = background7;
			themeSidebarButtonActiveStyle.active.background = background7;
			themeSidebarButtonActiveStyle.normal.textColor = val;
			themeSidebarButtonActiveStyle.hover.textColor = val;
			themeSidebarButtonActiveStyle.active.textColor = val;
			themeTopTabStyle = new GUIStyle(GUI.skin.box);
			themeTopTabStyle.normal.background = background8;
			themeTopTabStyle.onNormal.background = background8;
			themeTopTabStyle.border = new RectOffset(5, 5, 5, 5);
			themeTopTabActiveStyle = new GUIStyle(GUI.skin.box);
			themeTopTabActiveStyle.normal.background = background9;
			themeTopTabActiveStyle.onNormal.background = background9;
			themeTopTabActiveStyle.border = new RectOffset(5, 5, 5, 5);
			themePrimaryButtonStyle = new GUIStyle(GUI.skin.button);
			themePrimaryButtonStyle.normal.background = background10;
			themePrimaryButtonStyle.hover.background = background11;
			themePrimaryButtonStyle.active.background = background11;
			themePrimaryButtonStyle.fontStyle = (FontStyle)1;
			themePrimaryButtonStyle.fontSize = 13;
			themePrimaryButtonStyle.normal.textColor = Color.white;
			themePrimaryButtonStyle.hover.textColor = Color.white;
			themePrimaryButtonStyle.active.textColor = Color.white;
			themeDangerButtonStyle = new GUIStyle(themePrimaryButtonStyle);
			themeDangerButtonStyle.normal.background = background12;
			themeDangerButtonStyle.hover.background = background13;
			themeDangerButtonStyle.active.background = background13;
			GUI.skin.label.normal.textColor = textColor;
			GUIStyle val2 = new GUIStyle(GUI.skin.button);
			val2.normal.background = background4;
			val2.hover.background = background5;
			val2.active.background = background6;
			val2.normal.textColor = textColor;
			val2.hover.textColor = textColor;
			val2.active.textColor = val;
			val2.fontStyle = (FontStyle)1;
			GUI.skin.button = val2;
			GUIStyle val3 = new GUIStyle(GUI.skin.toggle);
			val3.normal.textColor = textColor;
			val3.onNormal.textColor = val;
			val3.hover.textColor = val;
			val3.onHover.textColor = val;
			val3.active.textColor = val;
			val3.onActive.textColor = val;
			GUI.skin.toggle = val3;
			GUIStyle val4 = new GUIStyle(GUI.skin.box);
			val4.normal.background = background16;
			val4.onNormal.background = background16;
			val4.normal.textColor = textColor;
			GUI.skin.box = val4;
			GUIStyle val5 = new GUIStyle(GUI.skin.horizontalSlider);
			val5.normal.background = background14;
			val5.fixedHeight = 6f;
			val5.margin = new RectOffset(4, 4, 10, 10);
			GUI.skin.horizontalSlider = val5;
			GUIStyle val6 = new GUIStyle(GUI.skin.horizontalSliderThumb);
			val6.normal.background = background15;
			val6.hover.background = background15;
			val6.active.background = background15;
			val6.fixedWidth = 12f;
			val6.fixedHeight = 16f;
			GUI.skin.horizontalSliderThumb = val6;
			GUIStyle val7 = new GUIStyle(GUI.skin.textField);
			val7.normal.background = background17;
			val7.focused.background = background17;
			val7.hover.background = background17;
			val7.active.background = background17;
			val7.normal.textColor = textColor;
			val7.focused.textColor = Color.white;
			val7.padding = new RectOffset(8, 8, 4, 4);
			GUI.skin.textField = val7;
			GUIStyle val8 = new GUIStyle(GUI.skin.verticalScrollbar);
			val8.normal.background = MakeThemeTexture(new Color(0.12f, 0.11f, 0.17f, 1f));
			GUI.skin.verticalScrollbar = val8;
			GUIStyle val9 = new GUIStyle(GUI.skin.verticalScrollbarThumb);
			val9.normal.background = MakeThemeTexture(new Color(val.r, val.g, val.b, 0.86f));
			val9.hover.background = MakeThemeTexture(new Color(val.r, val.g, val.b, 0.96f));
			val9.active.background = background18;
			GUI.skin.verticalScrollbarThumb = val9;
			themeInitialized = true;
		}
	}

	private Texture2D MakeThemeTexture(Color color)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(1, 1, (TextureFormat)4, false);
		((Object)val).hideFlags = (HideFlags)32;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		val.SetPixel(0, 0, color);
		val.Apply();
		themeTextures.Add(val);
		return val;
	}

	private float DrawAutoFarmTab(int startY)
	{
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Expected O, but got Unknown
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		if (autoFarmSubTab == 1)
		{
			return DrawTreeFarmTab(startY);
		}
		if (autoFarmSubTab == 2)
		{
			return DrawNewSubTab(startY);
		}
		if (autoFarmSubTab == 3)
		{
			return InsectFarm.DrawTab(this, startY);
		}
		bool num = AnyRadarLootToggleEnabled();
		if (DrawPrimaryActionButton(label: autoFarmActive ? "DISABLE AUTO FORAGING" : "ENABLE AUTO FORAGING", rect: new Rect(20f, (float)startY, 260f, 40f)))
		{
			ToggleAutoFarm();
		}
		int num2 = startY + 50;
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(20f, (float)num2, 260f, 90f);
		GUI.Box(val, "");
		DrawCardOutline(val);
		GUIStyle val2 = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)4
		};
		GUI.Label(new Rect(20f, (float)num2 + 5f, 260f, 20f), "Status:", val2);
		float num3 = (float)num2 + 25f;
		GUIStyle val3 = new GUIStyle(GUI.skin.label);
		val3.fontSize = 16;
		val3.fontStyle = (FontStyle)1;
		val3.alignment = (TextAnchor)4;
		if (!num)
		{
			val3.normal.textColor = Color.red;
			if (autoFarmActive)
			{
				autoFarmActive = false;
				autoFarmEnabled = false;
				gameSpeed = 1f;
				farmState = AutoFarmState.Idle;
				autoFarmAutoStopAt = -1f;
			}
			GUI.Label(new Rect(20f, num3, 260f, 60f), "✗ No radar toggles selected", val3);
		}
		else if (autoFarmStatus == "NO_TOGGLES_ERROR")
		{
			val3.normal.textColor = Color.red;
			GUI.Label(new Rect(20f, num3, 260f, 60f), "✗ No radar toggles selected\n   Auto Farm disabled...", val3);
		}
		else if (autoFarmStatus == "RADAR_OFF_ERROR")
		{
			val3.normal.textColor = Color.red;
			GUI.Label(new Rect(20f, num3, 260f, 60f), "✗ Radar is OFF!\n   Enable Radar first.", val3);
		}
		else if (!autoFarmActive && (autoFarmStatus == "READY" || autoFarmStatus == "Idle" || autoFarmStatus == "NO_TOGGLES"))
		{
			val3.normal.textColor = Color.green;
			GUI.Label(new Rect(20f, num3, 260f, 30f), "✓ Ready", val3);
		}
		else
		{
			val3.normal.textColor = Color.white;
			GUI.Label(new Rect(20f, num3, 260f, 60f), autoFarmStatus, val3);
			if (cameraStuckDisplayTimer > 0f)
			{
				GUIStyle val4 = new GUIStyle(GUI.skin.label);
				val4.fontSize = 14;
				val4.fontStyle = (FontStyle)1;
				val4.normal.textColor = Color.red;
				val4.alignment = (TextAnchor)4;
				GUI.Label(new Rect(20f, num3 + 30f, 260f, 30f), "⚠\ufe0f Camera Stuck Attempting Fix!", val4);
			}
		}
		num2 += 100;
		GUI.Label(new Rect(20f, (float)num2, 260f, 20f), $"Area Load Delay: {(int)areaLoadDelay}s");
		num2 += 22;
		num2 += 8;
		float num4 = areaLoadDelay;
		areaLoadDelay = Mathf.Round(DrawAccentSlider(new Rect(20f, (float)num2, 260f, 20f), areaLoadDelay, 1f, 10f));
		if (areaLoadDelay != num4)
		{
			try
			{
				SaveKeybinds(showNotification: false);
			}
			catch
			{
			}
		}
		num2 += 30;
		bool flag = DrawSwitchToggle(new Rect(20f, (float)num2, 260f, 25f), auraFarmEnabled, "Aura Farm");
		if (flag != auraFarmEnabled)
		{
			SetAuraFarmEnabled(flag);
		}
		num2 += 28;
		GUIStyle val5 = new GUIStyle(GUI.skin.label);
		val5.fontSize = 12;
		string text;
		if (!auraFarmEnabled)
		{
			val5.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
			text = "Resolver: STANDBY";
		}
		else if (auraFarmMethodsReady)
		{
			val5.normal.textColor = new Color(0.45f, 1f, 0.55f);
			text = "Resolver: READY";
		}
		else
		{
			val5.normal.textColor = new Color(1f, 0.7f, 0.45f);
			text = "Resolver: RESOLVING / NOT READY";
		}
		GUI.Label(new Rect(20f, (float)num2, 320f, 18f), text, val5);
		num2 += 26;
		autoFarmAutoStopEnabled = DrawSwitchToggle(new Rect(20f, (float)num2, 260f, 25f), autoFarmAutoStopEnabled, "Auto Stop Timer");
		num2 += 30;
		if (autoFarmAutoStopEnabled)
		{
			GUIStyle val6 = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12
			};
			GUI.Label(new Rect(20f, (float)num2, 260f, 18f), "Timer (HH:MM:SS)", val6);
			num2 += 20;
			GUI.Label(new Rect(20f, (float)num2, 45f, 20f), "H", val6);
			autoFarmAutoStopHoursInput = GUI.TextField(new Rect(35f, (float)num2, 55f, 22f), autoFarmAutoStopHoursInput, 2);
			GUI.Label(new Rect(95f, (float)num2, 10f, 20f), ":", val6);
			GUI.Label(new Rect(108f, (float)num2, 45f, 20f), "M", val6);
			autoFarmAutoStopMinutesInput = GUI.TextField(new Rect(123f, (float)num2, 55f, 22f), autoFarmAutoStopMinutesInput, 2);
			GUI.Label(new Rect(183f, (float)num2, 10f, 20f), ":", val6);
			GUI.Label(new Rect(196f, (float)num2, 45f, 20f), "S", val6);
			autoFarmAutoStopSecondsInput = GUI.TextField(new Rect(211f, (float)num2, 55f, 22f), autoFarmAutoStopSecondsInput, 2);
			num2 += 28;
			if (int.TryParse(autoFarmAutoStopHoursInput, out var result))
			{
				autoFarmAutoStopHours = Mathf.Clamp(result, 0, 23);
				autoFarmAutoStopHoursInput = autoFarmAutoStopHours.ToString();
			}
			if (int.TryParse(autoFarmAutoStopMinutesInput, out result))
			{
				autoFarmAutoStopMinutes = Mathf.Clamp(result, 0, 59);
				autoFarmAutoStopMinutesInput = autoFarmAutoStopMinutes.ToString();
			}
			if (int.TryParse(autoFarmAutoStopSecondsInput, out result))
			{
				autoFarmAutoStopSeconds = Mathf.Clamp(result, 0, 59);
				autoFarmAutoStopSecondsInput = autoFarmAutoStopSeconds.ToString();
			}
			int num5 = GetAutoFarmAutoStopSeconds();
			if (num5 <= 0)
			{
				Color color = GUI.color;
				GUI.color = new Color(1f, 0.45f, 0.45f);
				GUI.Label(new Rect(20f, (float)num2, 300f, 20f), "Set at least 1 second to enable auto-stop.", val6);
				GUI.color = color;
				num2 += 24;
			}
			else
			{
				GUI.Label(new Rect(20f, (float)num2, 320f, 20f), "Auto-stop after: " + FormatDurationHms(num5), val6);
				num2 += 22;
				if (autoFarmActive && autoFarmAutoStopAt > 0f)
				{
					int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(autoFarmAutoStopAt - Time.unscaledTime));
					GUI.Label(new Rect(20f, (float)num2, 320f, 20f), "Time remaining: " + FormatDurationHms(totalSeconds), val6);
					num2 += 22;
				}
			}
		}
		GUI.Label(new Rect(20f, (float)num2, 260f, 20f), "LOOT PRIORITIES");
		num2 += 25;
		int num6 = num2;
		int num7 = 20;
		int num8 = 250;
		int num9 = 200;
		int num10 = num6;
		GUI.Label(new Rect((float)num7, (float)num10, (float)num9, 20f), "Mushrooms:");
		num10 += 22;
		priorityOysterMushroom = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityOysterMushroom, "Oyster Mushroom");
		num10 += 22;
		priorityButtonMushroom = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityButtonMushroom, "Button Mushroom");
		num10 += 22;
		priorityPennyBun = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityPennyBun, "Penny Bun");
		num10 += 22;
		priorityShiitake = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityShiitake, "Shiitake");
		num10 += 22;
		priorityTruffle = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityTruffle, "Truffle");
		num10 += 28;
		GUI.Label(new Rect((float)num7, (float)num10, (float)num9, 20f), "Events:");
		num10 += 22;
		priorityFiddlehead = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityFiddlehead, "Fiddlehead");
		num10 += 22;
		priorityTallMustard = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityTallMustard, "Tall Mustard");
		num10 += 22;
		priorityBurdock = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityBurdock, "Burdock");
		num10 += 22;
		priorityMustardGreens = DrawSwitchToggle(new Rect((float)(num7 + 20), (float)num10, (float)(num9 - 10), 20f), priorityMustardGreens, "Mustard Greens");
		num10 += 22;
		int num11 = num6;
		GUI.Label(new Rect((float)num8, (float)num11, (float)num9, 20f), "Other:");
		num11 += 22;
		priorityBlueberry = DrawSwitchToggle(new Rect((float)(num8 + 20), (float)num11, (float)(num9 - 10), 20f), priorityBlueberry, "Blueberries");
		num11 += 22;
		priorityRaspberry = DrawSwitchToggle(new Rect((float)(num8 + 20), (float)num11, (float)(num9 - 10), 20f), priorityRaspberry, "Raspberries");
		num11 += 22;
		priorityBubble = DrawSwitchToggle(new Rect((float)(num8 + 20), (float)num11, (float)(num9 - 10), 20f), priorityBubble, "Bubbles");
		num11 += 22;
		priorityInsect = DrawSwitchToggle(new Rect((float)(num8 + 20), (float)num11, (float)(num9 - 10), 20f), priorityInsect, "Insects");
		num11 += 30;
		num2 = Mathf.Max(num10, num11) + 20;
		Vector3? activePriorityLocation = GetActivePriorityLocation();
		if (activePriorityLocation.HasValue)
		{
			GUI.Label(new Rect(20f, (float)num2, 260f, 50f), $"Priority Location:\n{activePriorityLocation.Value.x:F1}, {activePriorityLocation.Value.y:F1}, {activePriorityLocation.Value.z:F1}\n(Will visit FIRST)", GUI.skin.label);
			num2 += 60;
		}
		else
		{
			GUI.Label(new Rect(20f, (float)num2, 260f, 20f), "Priority Location: None");
			num2 += 30;
		}
		GUI.Label(new Rect(20f, (float)num2, 260f, 180f), "Auto Foraging will:\n• Enable x5.0 GameSpeed\n• Teleport to closest node\n• Auto-rotate camera if stuck\n• Respect radar toggles for foraging\n• Skip nodes on cooldown\n• Cycle through locations if nothing is found\n• PRIORITIZE selected loot types first\n• SEEK priority locations FIRST when enabled");
		return (float)num2 + 190f;
	}

	private float DrawTreeFarmTab(int startY)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 35f), "Equip Axe"))
		{
			StartToolEquipRequest(1);
		}
		num += 45;
		string label = (autoResourceFarmEnabled ? "DISABLE CHOP & MINE" : "ENABLE CHOP & MINE");
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 40f), label))
		{
			ToggleResourceFarm();
		}
		num += 50;
		GUI.Label(new Rect(20f, (float)num, 320f, 24f), "Status: " + GetResourceFarmStatus());
		num += 28;
		GUI.Label(new Rect(20f, (float)num, 320f, 24f), $"Available: {GetTotalAvailableResources()}");
		num += 28;
		GUI.Label(new Rect(20f, (float)num, 320f, 24f), $"Markers: {resourceMarkerPositions.Count}");
		num += 32;
		autoResourceFarmAutoStopEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), autoResourceFarmAutoStopEnabled, "Auto Stop Timer");
		num += 30;
		if (autoResourceFarmAutoStopEnabled)
		{
			GUIStyle val = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12
			};
			GUI.Label(new Rect(20f, (float)num, 260f, 18f), "Timer (HH:MM:SS)", val);
			num += 20;
			GUI.Label(new Rect(20f, (float)num, 45f, 20f), "H", val);
			autoResourceFarmAutoStopHoursInput = GUI.TextField(new Rect(35f, (float)num, 55f, 22f), autoResourceFarmAutoStopHoursInput, 2);
			GUI.Label(new Rect(95f, (float)num, 10f, 20f), ":", val);
			GUI.Label(new Rect(108f, (float)num, 45f, 20f), "M", val);
			autoResourceFarmAutoStopMinutesInput = GUI.TextField(new Rect(123f, (float)num, 55f, 22f), autoResourceFarmAutoStopMinutesInput, 2);
			GUI.Label(new Rect(183f, (float)num, 10f, 20f), ":", val);
			GUI.Label(new Rect(196f, (float)num, 45f, 20f), "S", val);
			autoResourceFarmAutoStopSecondsInput = GUI.TextField(new Rect(211f, (float)num, 55f, 22f), autoResourceFarmAutoStopSecondsInput, 2);
			num += 28;
			if (int.TryParse(autoResourceFarmAutoStopHoursInput, out var result))
			{
				autoResourceFarmAutoStopHours = Mathf.Clamp(result, 0, 23);
				autoResourceFarmAutoStopHoursInput = autoResourceFarmAutoStopHours.ToString();
			}
			if (int.TryParse(autoResourceFarmAutoStopMinutesInput, out result))
			{
				autoResourceFarmAutoStopMinutes = Mathf.Clamp(result, 0, 59);
				autoResourceFarmAutoStopMinutesInput = autoResourceFarmAutoStopMinutes.ToString();
			}
			if (int.TryParse(autoResourceFarmAutoStopSecondsInput, out result))
			{
				autoResourceFarmAutoStopSeconds = Mathf.Clamp(result, 0, 59);
				autoResourceFarmAutoStopSecondsInput = autoResourceFarmAutoStopSeconds.ToString();
			}
			int num2 = GetAutoResourceFarmAutoStopSeconds();
			if (num2 <= 0)
			{
				Color color = GUI.color;
				GUI.color = new Color(1f, 0.45f, 0.45f);
				GUI.Label(new Rect(20f, (float)num, 300f, 20f), "Set at least 1 second to enable auto-stop.", val);
				GUI.color = color;
				num += 24;
			}
			else
			{
				GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Auto-stop after: " + FormatDurationHms(num2), val);
				num += 22;
				if (autoResourceFarmEnabled && autoResourceFarmAutoStopAt > 0f)
				{
					int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(autoResourceFarmAutoStopAt - Time.unscaledTime));
					GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Time remaining: " + FormatDurationHms(totalSeconds), val);
					num += 22;
				}
			}
		}
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Teleport Cooldown: {resourceTeleportCooldown:F1}s");
		num += 22;
		float num3 = resourceTeleportCooldown;
		resourceTeleportCooldown = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), resourceTeleportCooldown, 0f, 10f);
		if (Math.Abs(resourceTeleportCooldown - num3) > 0.0001f)
		{
			try
			{
				SaveKeybinds(showNotification: false);
			}
			catch
			{
			}
		}
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Click Duration: {resourceClickDuration:F1}s");
		num += 22;
		float num4 = resourceClickDuration;
		resourceClickDuration = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), resourceClickDuration, 0.1f, 5f);
		if (Math.Abs(resourceClickDuration - num4) > 0.0001f)
		{
			try
			{
				SaveKeybinds(showNotification: false);
			}
			catch
			{
			}
		}
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Auto-Repair Tool (Paused TP FARM): {resourceAutoRepairPauseSeconds:F0}s");
		num += 22;
		float num5 = resourceAutoRepairPauseSeconds;
		resourceAutoRepairPauseSeconds = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), resourceAutoRepairPauseSeconds, 0f, 60f);
		if (Math.Abs(resourceAutoRepairPauseSeconds - num5) > 0.0001f)
		{
			try
			{
				SaveKeybinds(showNotification: false);
			}
			catch
			{
			}
		}
		num += 30;
		farmRocks = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), farmRocks, "Farm Rocks");
		num += 25;
		farmOres = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), farmOres, "Farm Ores");
		num += 25;
		farmTrees = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), farmTrees, "Farm Trees");
		num += 25;
		farmRareTrees = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), farmRareTrees, "Farm Rare Trees");
		num += 25;
		farmAppleTrees = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), farmAppleTrees, "Farm Apple Trees");
		num += 25;
		farmOrangeTrees = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), farmOrangeTrees, "Farm Mandarin Trees");
		num += 28;
		if (DrawDangerActionButton(new Rect(20f, (float)num, 260f, 35f), "Reset Cooldowns"))
		{
			ResetAllCooldowns();
		}
		num += 45;
		GUI.Label(new Rect(20f, (float)num, 360f, 120f), "Chop & Mine flow:\n• Build list of available markers\n• Shuffle and teleport to markers\n• Simulate F key for configured duration\n• Mark resource collected and set cooldowns");
		return (float)num + 120f;
	}

	private float DrawNewSubTab(int startY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			fontSize = 12
		};
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 35f), "Equip Rod"))
		{
			StartToolEquipRequest(3);
		}
		num += 45;
		bool flag = (autoFishLogic != null && autoFishLogic.autoFishEnabled) || (autoFishFarm != null && autoFishFarm.farmEnabled);
		GUI.enabled = !flag;
		autoFishTeleportEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), autoFishTeleportEnabled, "Teleport Fishing");
		GUI.enabled = true;
		num += 30;
		string label = (flag ? "Disable Auto Fishing" : "Enable Auto Fishing");
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 35f), label))
		{
			if (flag)
			{
				StopAllAutoFishing();
			}
			else
			{
				if (autoFishTeleportEnabled)
				{
					if (autoFishFarm != null)
					{
						autoFishFarm.ToggleFarm();
					}
				}
				else if (autoFishLogic != null)
				{
					autoFishLogic.ToggleAutoFish();
				}
				showFishShadowRadar = true;
				isRadarActive = true;
				RunRadar();
			}
		}
		num += 45;
		if (flag || autoFishFarm != null || autoFishLogic != null)
		{
			if (autoFishTeleportEnabled && autoFishFarm != null)
			{
				autoFishFarmAutoStopEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), autoFishFarmAutoStopEnabled, "Auto Stop Timer");
				num += 30;
				if (autoFishFarmAutoStopEnabled)
				{
					GUIStyle val2 = new GUIStyle(GUI.skin.label)
					{
						fontSize = 12
					};
					GUI.Label(new Rect(20f, (float)num, 260f, 18f), "Timer (HH:MM:SS)", val2);
					num += 20;
					GUI.Label(new Rect(20f, (float)num, 45f, 20f), "H", val2);
					autoFishFarmAutoStopHoursInput = GUI.TextField(new Rect(35f, (float)num, 55f, 22f), autoFishFarmAutoStopHoursInput, 2);
					GUI.Label(new Rect(95f, (float)num, 10f, 20f), ":", val2);
					GUI.Label(new Rect(108f, (float)num, 45f, 20f), "M", val2);
					autoFishFarmAutoStopMinutesInput = GUI.TextField(new Rect(123f, (float)num, 55f, 22f), autoFishFarmAutoStopMinutesInput, 2);
					GUI.Label(new Rect(183f, (float)num, 10f, 20f), ":", val2);
					GUI.Label(new Rect(196f, (float)num, 45f, 20f), "S", val2);
					autoFishFarmAutoStopSecondsInput = GUI.TextField(new Rect(211f, (float)num, 55f, 22f), autoFishFarmAutoStopSecondsInput, 2);
					num += 28;
					if (int.TryParse(autoFishFarmAutoStopHoursInput, out var result))
					{
						autoFishFarmAutoStopHours = Mathf.Clamp(result, 0, 23);
						autoFishFarmAutoStopHoursInput = autoFishFarmAutoStopHours.ToString();
					}
					if (int.TryParse(autoFishFarmAutoStopMinutesInput, out result))
					{
						autoFishFarmAutoStopMinutes = Mathf.Clamp(result, 0, 59);
						autoFishFarmAutoStopMinutesInput = autoFishFarmAutoStopMinutes.ToString();
					}
					if (int.TryParse(autoFishFarmAutoStopSecondsInput, out result))
					{
						autoFishFarmAutoStopSeconds = Mathf.Clamp(result, 0, 59);
						autoFishFarmAutoStopSecondsInput = autoFishFarmAutoStopSeconds.ToString();
					}
					int num2 = GetAutoFishFarmAutoStopSeconds();
					if (num2 <= 0)
					{
						Color color = GUI.color;
						GUI.color = new Color(1f, 0.45f, 0.45f);
						GUI.Label(new Rect(20f, (float)num, 300f, 20f), "Set at least 1 second to enable auto-stop.", val2);
						GUI.color = color;
						num += 24;
					}
					else
					{
						GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Auto-stop after: " + FormatDurationHms(num2), val2);
						num += 22;
						if (autoFishFarm.farmEnabled && autoFishFarmAutoStopAt > 0f)
						{
							int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(autoFishFarmAutoStopAt - Time.unscaledTime));
							GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Time remaining: " + FormatDurationHms(totalSeconds), val2);
							num += 22;
						}
					}
				}
				GUI.Label(new Rect(20f, (float)num, 120f, 18f), "Scan Timeout", val);
				GUI.Label(new Rect(150f, (float)num, 120f, 18f), autoFishFarm.scanTimeout.ToString("F0") + "s", val);
				num += 18;
				float scanTimeout = autoFishFarm.scanTimeout;
				autoFishFarm.scanTimeout = DrawAccentSlider(new Rect(20f, (float)num, 260f, 18f), autoFishFarm.scanTimeout, 3f, 20f);
				if (Math.Abs(autoFishFarm.scanTimeout - scanTimeout) > 0.001f)
				{
					try
					{
						SaveKeybinds(showNotification: false);
					}
					catch
					{
					}
				}
				num += 26;
				GUI.Label(new Rect(20f, (float)num, 120f, 18f), "Teleport Delay", val);
				GUI.Label(new Rect(150f, (float)num, 120f, 18f), autoFishFarm.teleportDelay.ToString("F1") + "s", val);
				num += 18;
				float teleportDelay = autoFishFarm.teleportDelay;
				autoFishFarm.teleportDelay = DrawAccentSlider(new Rect(20f, (float)num, 260f, 18f), autoFishFarm.teleportDelay, 1f, 5f);
				if (Math.Abs(autoFishFarm.teleportDelay - teleportDelay) > 0.001f)
				{
					try
					{
						SaveKeybinds(showNotification: false);
					}
					catch
					{
					}
				}
				num += 28;
			}
			else if (!autoFishTeleportEnabled && autoFishLogic != null)
			{
				GUI.Label(new Rect(20f, (float)num, 150f, 18f), "Fish Detect Range", val);
				GUI.Label(new Rect(170f, (float)num, 110f, 18f), autoFishLogic.fishShadowDetectRange.ToString("F1") + "m", val);
				num += 18;
				float fishShadowDetectRange = autoFishLogic.fishShadowDetectRange;
				autoFishLogic.fishShadowDetectRange = DrawAccentSlider(new Rect(20f, (float)num, 260f, 18f), autoFishLogic.fishShadowDetectRange, 1f, 20f);
				if (Math.Abs(autoFishLogic.fishShadowDetectRange - fishShadowDetectRange) > 0.001f)
				{
					try
					{
						SaveKeybinds(showNotification: false);
					}
					catch
					{
					}
				}
				num += 26;
				GUI.Label(new Rect(20f, (float)num, 150f, 18f), "Max Reel", val);
				GUI.Label(new Rect(170f, (float)num, 110f, 18f), autoFishLogic.reelMaxDuration.ToString("F0") + "s", val);
				num += 18;
				autoFishLogic.reelMaxDuration = Mathf.Round(DrawAccentSlider(new Rect(20f, (float)num, 260f, 18f), autoFishLogic.reelMaxDuration, 10f, 120f));
				num += 26;
				GUI.Label(new Rect(20f, (float)num, 120f, 18f), "Hold Time", val);
				GUI.Label(new Rect(120f, (float)num, 60f, 18f), autoFishLogic.reelHoldDuration.ToString("F1") + "s", val);
				GUI.Label(new Rect(185f, (float)num, 95f, 18f), "Pause", val);
				GUI.Label(new Rect(255f, (float)num, 60f, 18f), autoFishLogic.reelPauseDuration.ToString("F1") + "s", val);
				num += 18;
				float reelHoldDuration = autoFishLogic.reelHoldDuration;
				float reelPauseDuration = autoFishLogic.reelPauseDuration;
				autoFishLogic.reelHoldDuration = DrawAccentSlider(new Rect(20f, (float)num, 125f, 18f), autoFishLogic.reelHoldDuration, 1f, 8f);
				autoFishLogic.reelPauseDuration = DrawAccentSlider(new Rect(155f, (float)num, 125f, 18f), autoFishLogic.reelPauseDuration, 0.2f, 2f);
				if (Math.Abs(autoFishLogic.reelHoldDuration - reelHoldDuration) > 0.001f || Math.Abs(autoFishLogic.reelPauseDuration - reelPauseDuration) > 0.001f)
				{
					try
					{
						SaveKeybinds(showNotification: false);
					}
					catch
					{
					}
				}
				num += 26;
			}
		}
		return (float)num + 20f;
	}

	private float DrawAutomationTab(int startY)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_114d: Unknown result type (might be due to invalid IL or missing references)
		//IL_118f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Expected O, but got Unknown
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1118: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_129f: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b0: Expected O, but got Unknown
		//IL_12ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1305: Unknown result type (might be due to invalid IL or missing references)
		//IL_1009: Unknown result type (might be due to invalid IL or missing references)
		//IL_104b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1340: Unknown result type (might be due to invalid IL or missing references)
		//IL_137c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f02: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Expected O, but got Unknown
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Expected O, but got Unknown
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Expected O, but got Unknown
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Expected O, but got Unknown
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Expected O, but got Unknown
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		int num = startY + 25;
		if (automationSubTab == 0)
		{
			autoFarmEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), autoFarmEnabled, "Auto Collect");
			num += 25;
			if (autoFarmEnabled)
			{
				GUI.Label(new Rect(40f, (float)num, 240f, 20f), "Collect Types:");
				num += 22;
				collectMushrooms = DrawSwitchToggle(new Rect(40f, (float)num, 240f, 20f), collectMushrooms, "  Mushrooms");
				num += 22;
				collectBerries = DrawSwitchToggle(new Rect(40f, (float)num, 240f, 20f), collectBerries, "  Berries / Bushes / Plants");
				num += 26;
				collectEventResources = DrawSwitchToggle(new Rect(40f, (float)num, 240f, 20f), collectEventResources, "  Event Resources");
				num += 32;
			}
			else
			{
				num += 5;
			}
			bypassEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), bypassEnabled, "Hide UI + Player (Client Side)");
			num += 30;
			birdVacuumEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), birdVacuumEnabled, "Bird Vacuum (Client Side)");
			num += 35;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Game Speed: {gameSpeed:F1}x");
			num += 22;
			float num2 = gameSpeed;
			gameSpeed = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), gameSpeed, 1f, 10f);
			if (Math.Abs(gameSpeed - num2) > 0.0001f)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 30;
			bool flag = customCameraFOVEnabled;
			customCameraFOVEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), customCameraFOVEnabled, "Custom Camera FOV");
			if (customCameraFOVEnabled != flag)
			{
				if (customCameraFOVEnabled)
				{
					ApplyCameraFOV();
				}
				else
				{
					RestoreCameraFOV();
				}
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 30;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Camera FOV: {cameraFOV:F0}°");
			num += 22;
			float num3 = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), cameraFOV, 30f, 120f);
			if (num3 != cameraFOV)
			{
				cameraFOV = num3;
				if (customCameraFOVEnabled)
				{
					ApplyCameraFOV();
				}
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 40;
			if (DrawDangerActionButton(new Rect(20f, (float)num, 260f, 35f), "DISABLE ALL"))
			{
				autoFarmEnabled = false;
				bypassEnabled = false;
				birdVacuumEnabled = false;
				antiAfkEnabled = false;
				AutoFishLogic.SimulateMouseButton0 = false;
				AutoFishLogic.SimulateMouseButton0Down = false;
				antiAfkMouseDownClearAt = 0f;
				antiAfkMouseHoldClearAt = 0f;
				StopAutoCookInternal("Disabled");
				pendingToolEquipType = 0;
				isAutoEating = false;
				SetAuraFarmEnabled(enabled: false);
				StopTreeFarm("Stopped");
				cookingCleanupMode = false;
				gameSpeed = 1f;
				customCameraFOVEnabled = false;
				cameraFOV = 60f;
				noclipEnabled = false;
				OverridePlayerPosition = false;
				noclipBoostMultiplier = 2f;
				RestoreCameraFOV();
			}
			num += 45;
			return (float)num + 170f;
		}
		if (automationSubTab == 1)
		{
			GUI.Label(new Rect(20f, (float)num, 260f, 24f), "Bag Automation");
			num += 35;
			if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 35f), "REFRESH & SCAN"))
			{
				RefreshBulkSelectorCache();
			}
			num += 40;
			string text = (isRepairing ? $"Running (step {repairStep})" : "Idle");
			string text2 = (isAutoEating ? $"Running (step {autoEatStep}) - {autoEatFoodOptions[autoEatFoodType]}" : "Idle");
			string currentEnergyDisplay = GetCurrentEnergyDisplay();
			GUI.Label(new Rect(20f, (float)num, 160f, 24f), "Repair Status: " + text);
			GUI.Label(new Rect(180f, (float)num, 160f, 24f), "Eat Status: " + text2);
			num += 24;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Current Energy: " + currentEnergyDisplay);
			num += 26;
			if (DrawPrimaryActionButton(new Rect(20f, (float)num, 120f, 35f), "Auto Repair"))
			{
				if (!isRepairing && !isAutoEating)
				{
					MelonLogger.Msg("[AutoRepair] UI button requested StartRepair");
					StartRepair();
					AddMenuNotification("Auto Repair started", new Color(0.45f, 1f, 0.55f));
				}
				else
				{
					AddMenuNotification("Bag automation already running", new Color(1f, 0.85f, 0.35f));
				}
			}
			if (GUI.Button(new Rect(160f, (float)num, 125f, 35f), "Eat Selected Food", themePrimaryButtonStyle))
			{
				if (!isRepairing && !isAutoEating)
				{
					StartAutoEat(forceSingleUse: true);
					AddMenuNotification("Auto Eat started (" + autoEatFoodOptions[autoEatFoodType] + ")", new Color(0.45f, 1f, 0.55f));
				}
				else
				{
					AddMenuNotification("Auto Eat already running", new Color(1f, 0.55f, 0.55f));
				}
			}
			num += 45;
			GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Auto Eat will continue until energy is full.");
			num += 30;
			bool flag2 = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), repairTeleportBackEnabled, "Repair Teleport Backward");
			if (flag2 != repairTeleportBackEnabled)
			{
				repairTeleportBackEnabled = flag2;
				SaveKeybinds(showNotification: false);
			}
			num += 30;
			GUIStyle val = new GUIStyle(GUI.skin.label);
			val.fontSize = 13;
			val.fontStyle = (FontStyle)1;
			val.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
			GUIStyle val2 = new GUIStyle(GUI.skin.label);
			val2.fontSize = 13;
			val2.fontStyle = (FontStyle)1;
			val2.alignment = (TextAnchor)3;
			val2.normal.textColor = Color.white;
			GUIStyle val3 = new GUIStyle(GUI.skin.label);
			val3.fontSize = 12;
			val3.fontStyle = (FontStyle)1;
			val3.alignment = (TextAnchor)4;
			val3.normal.textColor = new Color(uiAccentR, uiAccentG, uiAccentB);
			GUIStyle val4 = new GUIStyle(GUI.skin.label);
			val4.fontSize = 13;
			val4.fontStyle = (FontStyle)1;
			val4.alignment = (TextAnchor)4;
			val4.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
			GUIStyle val5 = new GUIStyle(val4);
			val5.normal.textColor = Color.white;
			float num4 = 78f;
			float num5 = 110f;
			float num6 = 160f;
			float num7 = 28f;
			float num8 = 36f;
			float num9 = (autoRepairDropdownOpen ? ((float)autoRepairOptions.Length * 30f + 8f + 6f) : 0f);
			float num10 = num;
			float num11 = num10 + num8 + num9;
			Rect val6 = default(Rect);
			((Rect)(ref val6))._002Ector(num5, num10, num6, num7);
			Rect val7 = default(Rect);
			((Rect)(ref val7))._002Ector(num5, num11, num6, num7);
			GUI.Label(new Rect(20f, num10 + 3f, num4, 22f), "Repair Kit", val);
			GUI.Label(new Rect(20f, num11 + 3f, num4, 22f), "Food Type", val);
			GUI.Box(val6, "", themeTopTabStyle ?? themePanelStyle ?? GUI.skin.box);
			DrawCardOutline(val6);
			if (GUI.Button(val6, "", GUIStyle.none))
			{
				autoRepairDropdownOpen = !autoRepairDropdownOpen;
				if (autoRepairDropdownOpen)
				{
					autoEatFoodDropdownOpen = false;
				}
			}
			GUI.Label(new Rect(((Rect)(ref val6)).x + 12f, ((Rect)(ref val6)).y + 1f, ((Rect)(ref val6)).width - 34f, ((Rect)(ref val6)).height - 2f), autoRepairOptions[autoRepairType], val2);
			GUI.Label(new Rect(((Rect)(ref val6)).xMax - 24f, ((Rect)(ref val6)).y + 1f, 16f, ((Rect)(ref val6)).height - 2f), autoRepairDropdownOpen ? "▲" : "▼", val3);
			GUI.Box(val7, "", themeTopTabStyle ?? themePanelStyle ?? GUI.skin.box);
			DrawCardOutline(val7);
			if (GUI.Button(val7, "", GUIStyle.none))
			{
				autoEatFoodDropdownOpen = !autoEatFoodDropdownOpen;
				if (autoEatFoodDropdownOpen)
				{
					autoRepairDropdownOpen = false;
				}
			}
			GUI.Label(new Rect(((Rect)(ref val7)).x + 12f, ((Rect)(ref val7)).y + 1f, ((Rect)(ref val7)).width - 34f, ((Rect)(ref val7)).height - 2f), autoEatFoodOptions[autoEatFoodType], val2);
			GUI.Label(new Rect(((Rect)(ref val7)).xMax - 24f, ((Rect)(ref val7)).y + 1f, 16f, ((Rect)(ref val7)).height - 2f), autoEatFoodDropdownOpen ? "▲" : "▼", val3);
			if (autoRepairDropdownOpen)
			{
				float num12 = (float)autoRepairOptions.Length * 30f + 8f;
				Rect val8 = default(Rect);
				((Rect)(ref val8))._002Ector(((Rect)(ref val6)).x, ((Rect)(ref val6)).yMax + 4f, ((Rect)(ref val6)).width, num12);
				GUI.Box(val8, "", themeContentStyle ?? themePanelStyle ?? GUI.skin.box);
				DrawCardOutline(val8);
				for (int i = 0; i < autoRepairOptions.Length; i++)
				{
					Rect val9 = new Rect(((Rect)(ref val8)).x + 4f, ((Rect)(ref val8)).y + 4f + (float)i * 30f, ((Rect)(ref val8)).width - 8f, 26f);
					bool flag3 = i == autoRepairType;
					GUI.Box(val9, "", flag3 ? (themeTopTabActiveStyle ?? themePrimaryButtonStyle ?? GUI.skin.box) : (themeTopTabStyle ?? themePanelStyle ?? GUI.skin.box));
					if (GUI.Button(val9, "", GUIStyle.none))
					{
						autoRepairType = i;
						autoRepairDropdownOpen = false;
						SaveKeybinds(showNotification: false);
					}
					GUI.Label(val9, autoRepairOptions[i], flag3 ? val5 : val4);
				}
			}
			if (autoEatFoodDropdownOpen)
			{
				float num13 = (float)autoEatFoodOptions.Length * 30f + 8f;
				Rect val10 = default(Rect);
				((Rect)(ref val10))._002Ector(((Rect)(ref val7)).x, ((Rect)(ref val7)).yMax + 4f, ((Rect)(ref val7)).width, num13);
				GUI.Box(val10, "", themeContentStyle ?? themePanelStyle ?? GUI.skin.box);
				DrawCardOutline(val10);
				for (int j = 0; j < autoEatFoodOptions.Length; j++)
				{
					Rect val11 = new Rect(((Rect)(ref val10)).x + 4f, ((Rect)(ref val10)).y + 4f + (float)j * 30f, ((Rect)(ref val10)).width - 8f, 26f);
					bool flag4 = j == autoEatFoodType;
					GUI.Box(val11, "", flag4 ? (themeTopTabActiveStyle ?? themePrimaryButtonStyle ?? GUI.skin.box) : (themeTopTabStyle ?? themePanelStyle ?? GUI.skin.box));
					if (GUI.Button(val11, "", GUIStyle.none))
					{
						autoEatFoodType = j;
						autoEatFoodDropdownOpen = false;
						SaveKeybinds(showNotification: false);
					}
					GUI.Label(val11, autoEatFoodOptions[j], flag4 ? val5 : val4);
				}
			}
			num = Mathf.RoundToInt(((Rect)(ref val7)).y + num7 + 10f);
			if (autoEatFoodDropdownOpen)
			{
				num += Mathf.RoundToInt((float)autoEatFoodOptions.Length * 30f + 8f + 6f);
			}
			string text3 = ((autoEatFoodType == 5) ? "any food item" : autoEatFoodOptions[autoEatFoodType]);
			string text4 = ((autoRepairType == 2) ? "any repair kit" : autoRepairOptions[autoRepairType]);
			GUI.Label(new Rect(20f, (float)num, 340f, 48f), "Auto Repair: open bag → find " + text4 + " → Use → close bag\nAuto Eat: open bag → find " + text3 + " → Use → close bag");
			return (float)num + 60f;
		}
		if (automationSubTab == 2)
		{
			float num14 = 20f;
			GUI.Label(new Rect(num14, (float)num, 360f, 30f), "AUTO SNOW SCULPTURE");
			num += 40;
			bool flag5 = autoSnowEnabled;
			autoSnowEnabled = DrawSwitchToggle(new Rect(num14, (float)num, 360f, 30f), autoSnowEnabled, "❄\ufe0f Auto Snow Sculpture");
			if (autoSnowEnabled != flag5)
			{
				AddMenuNotification("Auto Snow Sculpture " + (autoSnowEnabled ? "Enabled" : "Disabled"), autoSnowEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			num += 40;
			if (autoSnowEnabled)
			{
				GUI.Box(new Rect(num14, (float)num, 520f, 80f), "");
				GUIStyle val12 = new GUIStyle(GUI.skin.label)
				{
					alignment = (TextAnchor)0,
					fontSize = 12
				};
				GUI.Label(new Rect(num14 + 10f, (float)num + 8f, 260f, 22f), $"Click Count: {snowClickCount}", val12);
				GUI.Label(new Rect(num14 + 10f, (float)num + 30f, 260f, 22f), $"Queue: {snowWidgetQueue.Count}", val12);
				num += 100;
			}
			else
			{
				num += 20;
			}
			GUI.Label(new Rect(num14, (float)num, 360f, 20f), $"Click Interval: {snowClickInterval * 1000f:F0}ms");
			num += 22;
			float num15 = snowClickInterval;
			snowClickInterval = UI_DrawAccentSlider(new Rect(num14, (float)num, 360f, 20f), snowClickInterval, 0.01f, 0.1f);
			if (Math.Abs(snowClickInterval - num15) > 1E-06f)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 34;
			bool flag6 = autoSculptureIconRapidEnabled;
			autoSculptureIconRapidEnabled = DrawSwitchToggle(new Rect(num14, (float)num, 360f, 26f), autoSculptureIconRapidEnabled, "Auto Click Icon");
			if (autoSculptureIconRapidEnabled != flag6)
			{
				AddMenuNotification("Auto Click Icon " + (autoSculptureIconRapidEnabled ? "Enabled" : "Disabled"), autoSculptureIconRapidEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
				if (!autoSculptureIconRapidEnabled)
				{
					lastSculptIconClickTime = 0f;
				}
			}
			num += 30;
			GUI.Label(new Rect(num14, (float)num, 360f, 20f), $"Interval: {sculptIconClickInterval * 1000f:F0}ms");
			num += 22;
			float num16 = sculptIconClickInterval;
			sculptIconClickInterval = UI_DrawAccentSlider(new Rect(num14, (float)num, 360f, 20f), sculptIconClickInterval, 0.01f, 0.5f);
			if (Math.Abs(sculptIconClickInterval - num16) > 1E-06f)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 30;
			return num;
		}
		if (automationSubTab == 3)
		{
			float num17 = 20f;
			GUI.Label(new Rect(num17, (float)num, 360f, 30f), "AUTO BUY (Cooking Store)");
			num += 40;
			bool flag7 = autoBuyEnabled;
			autoBuyEnabled = DrawSwitchToggle(new Rect(num17, (float)num, 360f, 30f), autoBuyEnabled, "Auto Buy: Teleport → Buy → Return");
			if (autoBuyEnabled != flag7)
			{
				if (autoBuyEnabled)
				{
					StartAutoBuy();
				}
				else
				{
					StopAutoBuy("Disabled");
				}
			}
			num += 40;
			if (autoBuyEnabled)
			{
				GUI.Box(new Rect(num17, (float)num, 520f, 80f), "");
				GUIStyle val13 = new GUIStyle(GUI.skin.label)
				{
					alignment = (TextAnchor)0,
					fontSize = 12
				};
				GUI.Label(new Rect(num17 + 10f, (float)num + 8f, 260f, 22f), $"State: {autoBuySubState}", val13);
				GUI.Label(new Rect(num17 + 10f, (float)num + 30f, 260f, 22f), $"Current Ingredient: {autoBuyCurrentIngredientIndex}", val13);
				num += 100;
			}
			else
			{
				num += 20;
			}
			GUI.Label(new Rect(num17, (float)num, 360f, 20f), $"Max per ingredient: {autoBuyMaxPerIngredient}");
			num += 22;
			int num18 = autoBuyMaxPerIngredient;
			autoBuyMaxPerIngredient = Mathf.RoundToInt(UI_DrawAccentSlider(new Rect(num17, (float)num, 360f, 20f), autoBuyMaxPerIngredient, 1f, 50f));
			if (autoBuyMaxPerIngredient != num18)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 30;
			return num;
		}
		if (automationSubTab == 4)
		{
			return DrawAutoCookTab(startY);
		}
		return num;
	}

	private float DrawAutoCookTab(int startY)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		string label = (autoCookEnabled ? "DISABLE AUTO COOK" : "ENABLE AUTO COOK");
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 40f), label))
		{
			if (autoCookEnabled)
			{
				StopAutoCookInternal("Disabled");
			}
			else
			{
				StartAutoCookInternal();
			}
		}
		num += 50;
		enablePlayerDetection = DrawSwitchToggle(new Rect(20f, (float)num, 240f, 25f), enablePlayerDetection, "Player Alert (25m)");
		num += 30;
		autoCookAutoStopEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), autoCookAutoStopEnabled, "Auto Stop Timer");
		num += 30;
		if (autoCookAutoStopEnabled)
		{
			GUIStyle val = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12
			};
			GUI.Label(new Rect(20f, (float)num, 260f, 18f), "Timer (HH:MM:SS)", val);
			num += 20;
			GUI.Label(new Rect(20f, (float)num, 45f, 20f), "H", val);
			autoCookAutoStopHoursInput = GUI.TextField(new Rect(35f, (float)num, 55f, 22f), autoCookAutoStopHoursInput, 2);
			GUI.Label(new Rect(95f, (float)num, 10f, 20f), ":", val);
			GUI.Label(new Rect(108f, (float)num, 45f, 20f), "M", val);
			autoCookAutoStopMinutesInput = GUI.TextField(new Rect(123f, (float)num, 55f, 22f), autoCookAutoStopMinutesInput, 2);
			GUI.Label(new Rect(183f, (float)num, 10f, 20f), ":", val);
			GUI.Label(new Rect(196f, (float)num, 45f, 20f), "S", val);
			autoCookAutoStopSecondsInput = GUI.TextField(new Rect(211f, (float)num, 55f, 22f), autoCookAutoStopSecondsInput, 2);
			num += 28;
			if (int.TryParse(autoCookAutoStopHoursInput, out var result))
			{
				autoCookAutoStopHours = Mathf.Clamp(result, 0, 23);
				autoCookAutoStopHoursInput = autoCookAutoStopHours.ToString();
			}
			if (int.TryParse(autoCookAutoStopMinutesInput, out result))
			{
				autoCookAutoStopMinutes = Mathf.Clamp(result, 0, 59);
				autoCookAutoStopMinutesInput = autoCookAutoStopMinutes.ToString();
			}
			if (int.TryParse(autoCookAutoStopSecondsInput, out result))
			{
				autoCookAutoStopSeconds = Mathf.Clamp(result, 0, 59);
				autoCookAutoStopSecondsInput = autoCookAutoStopSeconds.ToString();
			}
			int num2 = GetAutoCookAutoStopSeconds();
			if (num2 <= 0)
			{
				Color color = GUI.color;
				GUI.color = new Color(1f, 0.45f, 0.45f);
				GUI.Label(new Rect(20f, (float)num, 300f, 20f), "Set at least 1 second to enable auto-stop.", val);
				GUI.color = color;
				num += 24;
			}
			else
			{
				GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Auto-stop after: " + FormatDurationHms(num2), val);
				num += 22;
				if (autoCookEnabled && autoCookAutoStopAt > 0f)
				{
					int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(autoCookAutoStopAt - Time.unscaledTime));
					GUI.Label(new Rect(20f, (float)num, 320f, 20f), "Time remaining: " + FormatDurationHms(totalSeconds), val);
					num += 22;
				}
			}
		}
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Cooking Speed: {cookingAutoSpeed:F1}x");
		num += 22;
		float num3 = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), cookingAutoSpeed, 1f, 10f);
		if (num3 != cookingAutoSpeed)
		{
			cookingAutoSpeed = num3;
			try
			{
				SaveKeybinds(showNotification: false);
			}
			catch
			{
			}
			if (autoCookEnabled)
			{
				gameSpeed = cookingAutoSpeed;
			}
		}
		num += 30;
		bool flag = DrawSwitchToggle(new Rect(20f, (float)num, 240f, 25f), cookMovementEnabled, "Move While Cooking");
		if (flag != cookMovementEnabled)
		{
			cookMovementEnabled = flag;
			if (!flag && cookMoveKeyIndex >= 0)
			{
				TrySendMove(Vector2.zero);
				cookMoveKeyIndex = -1;
			}
		}
		num += 30;
		bool flag2 = DrawSwitchToggle(new Rect(20f, (float)num, 240f, 25f), cookingPatrolEnabled, "Enable Teleport Patrol");
		if (flag2 != cookingPatrolEnabled)
		{
			cookingPatrolEnabled = flag2;
			if (flag2 && autoCookEnabled && cookingPatrolPoints.Count > 0 && !isCookingPatrolActive)
			{
				isCookingPatrolActive = true;
				cookingPatrolCoroutine = MelonCoroutines.Start(CookingPatrolRoutine());
				MelonLogger.Msg("[Cooking Patrol] STARTED (toggle)");
			}
			else if (!flag2 && isCookingPatrolActive)
			{
				isCookingPatrolActive = false;
				if (cookingPatrolCoroutine != null)
				{
					MelonCoroutines.Stop(cookingPatrolCoroutine);
					cookingPatrolCoroutine = null;
					MelonLogger.Msg("[Cooking Patrol] STOPPED (toggle)");
				}
			}
		}
		num += 30;
		if (cookingPatrolEnabled)
		{
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Cooking Points: {cookingPatrolPoints.Count}");
			num += 25;
			GUI.Label(new Rect(20f, (float)num, 85f, 22f), "Save Name:");
			cookingPatrolSaveName = GUI.TextField(new Rect(105f, (float)num - 2f, 175f, 25f), cookingPatrolSaveName ?? "");
			num += 30;
			if (GUI.Button(new Rect(20f, (float)num, 82f, 35f), "SAVE"))
			{
				SaveCookingPatrolPoints(cookingPatrolSaveName);
			}
			if (GUI.Button(new Rect(109f, (float)num, 82f, 35f), "LOAD"))
			{
				LoadCookingPatrolPoints(cookingPatrolSaveName);
			}
			if (GUI.Button(new Rect(198f, (float)num, 82f, 35f), "DELETE"))
			{
				DeleteCookingPatrolSave(cookingPatrolSaveName);
			}
			num += 45;
			List<string> cookingPatrolSaveNames = GetCookingPatrolSaveNames();
			GUI.Label(new Rect(20f, (float)num, 260f, 18f), $"Saved Slots: {cookingPatrolSaveNames.Count}");
			num += 20;
			Rect val2 = default(Rect);
			((Rect)(ref val2))._002Ector(20f, (float)num, 260f, 104f);
			Rect val3 = default(Rect);
			((Rect)(ref val3))._002Ector(0f, 0f, 240f, Mathf.Max(104f, (float)cookingPatrolSaveNames.Count * 26f));
			cookingPatrolSaveScrollPos = GUI.BeginScrollView(val2, cookingPatrolSaveScrollPos, val3);
			int num4 = 0;
			foreach (string item in cookingPatrolSaveNames)
			{
				string text = (string.Equals(SanitizeCookingPatrolSaveName(cookingPatrolSaveName), item, StringComparison.OrdinalIgnoreCase) ? ("> " + item) : item);
				if (GUI.Button(new Rect(0f, (float)num4, 124f, 24f), text))
				{
					cookingPatrolSaveName = item;
				}
				if (GUI.Button(new Rect(128f, (float)num4, 52f, 24f), "Load"))
				{
					LoadCookingPatrolPoints(item);
				}
				if (GUI.Button(new Rect(184f, (float)num4, 52f, 24f), "Del"))
				{
					DeleteCookingPatrolSave(item);
					if (string.Equals(cookingPatrolSaveName, item, StringComparison.OrdinalIgnoreCase))
					{
						cookingPatrolSaveName = "";
					}
					break;
				}
				num4 += 26;
			}
			GUI.EndScrollView();
			num += 114;
			if (GUI.Button(new Rect(20f, (float)num, 260f, 40f), "ADD CURRENT POSITION + ROTATION"))
			{
				GameObject player = GetPlayer();
				if ((Object)(object)player != (Object)null)
				{
					Vector3 position = player.transform.position;
					Quaternion rotation = player.transform.rotation;
					cookingPatrolPoints.Add(new CookingPatrolPoint(position, rotation));
					MelonLogger.Msg($"Added cooking patrol point at {position} facing {((Quaternion)(ref rotation)).eulerAngles}");
					if (autoCookEnabled && cookingPatrolEnabled && cookingPatrolPoints.Count == 1 && !isCookingPatrolActive)
					{
						isCookingPatrolActive = true;
						cookingPatrolCoroutine = MelonCoroutines.Start(CookingPatrolRoutine());
						MelonLogger.Msg("[Cooking Patrol] STARTED");
					}
				}
			}
			num += 50;
			if (GUI.Button(new Rect(20f, (float)num, 260f, 35f), "CLEAR ALL"))
			{
				cookingPatrolPoints.Clear();
				MelonLogger.Msg("Cleared all cooking patrol points.");
				if (isCookingPatrolActive)
				{
					isCookingPatrolActive = false;
					if (cookingPatrolCoroutine != null)
					{
						MelonCoroutines.Stop(cookingPatrolCoroutine);
						cookingPatrolCoroutine = null;
						MelonLogger.Msg("[Cooking Patrol] STOPPED");
					}
				}
			}
			num += 45;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Wait Time: {cookingWaitAtSpot:F2}s");
			num += 22;
			float num5 = cookingWaitAtSpot;
			cookingWaitAtSpot = Mathf.Round(DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), cookingWaitAtSpot, 0.1f, 2f) * 100f) / 100f;
			if (Math.Abs(cookingWaitAtSpot - num5) > 0.0001f)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 40;
		}
		return (float)num + 20f;
	}

	private float DrawRadarSettingsTab(int startY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			fontSize = 16,
			fontStyle = (FontStyle)1
		};
		GUI.Label(new Rect(20f, (float)num, 520f, 24f), "RADAR SETTINGS", val);
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 200f, 20f), "Marker Style:");
		if (GUI.Button(new Rect(20f, (float)num + 22f, 120f, 28f), (radarMarkerStyle == 0) ? "Default ✓" : "Default") && radarMarkerStyle != 0)
		{
			radarMarkerStyle = 0;
			AddMenuNotification("Radar markers: Default", new Color(0.45f, 0.88f, 1f));
			SaveRadarSettings();
		}
		if (GUI.Button(new Rect(150f, (float)num + 22f, 160f, 28f), (radarMarkerStyle == 1) ? "Simple Text ✓" : "Simple Text") && radarMarkerStyle != 1)
		{
			radarMarkerStyle = 1;
			AddMenuNotification("Radar markers: Simple Text", new Color(0.45f, 0.88f, 1f));
			SaveRadarSettings();
		}
		num += 60;
		return num;
	}

	private void StartAutoCookInternal()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		autoCookEnabled = true;
		cookingCleanupMode = false;
		gameSpeed = cookingAutoSpeed;
		MelonLogger.Msg($"[Cooking] Bot STARTED (Auto Speed x{cookingAutoSpeed:F1})");
		AddMenuNotification("Auto Cook Enabled", new Color(0.45f, 1f, 0.55f));
		if (cookingPatrolEnabled && cookingPatrolPoints.Count > 0 && !isCookingPatrolActive)
		{
			isCookingPatrolActive = true;
			cookingPatrolCoroutine = MelonCoroutines.Start(CookingPatrolRoutine());
			MelonLogger.Msg("[Cooking Patrol] STARTED");
		}
		int num = GetAutoCookAutoStopSeconds();
		if (autoCookAutoStopEnabled && num > 0)
		{
			autoCookAutoStopAt = Time.unscaledTime + (float)num;
		}
		else
		{
			autoCookAutoStopAt = -1f;
		}
	}

	private void StopAutoCookInternal(string reason)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		bool num = autoCookEnabled || isCookingPatrolActive;
		autoCookEnabled = false;
		cookingCleanupMode = false;
		gameSpeed = 1f;
		if (cookMoveKeyIndex >= 0)
		{
			TrySendMove(Vector2.zero);
			cookMoveKeyIndex = -1;
		}
		isCookingPatrolActive = false;
		if (cookingPatrolCoroutine != null)
		{
			MelonCoroutines.Stop(cookingPatrolCoroutine);
			cookingPatrolCoroutine = null;
		}
		if (num)
		{
			MelonLogger.Msg("[Cooking] Bot STOPPED: " + reason);
			AddMenuNotification("Auto Cook " + reason, new Color(1f, 0.7f, 0.45f));
		}
	}

	private float DrawRadarTab(int startY)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		if (radarSubTab == 1)
		{
			return DrawRadarSettingsTab(startY);
		}
		string label = (isRadarActive ? "DISABLE RADAR" : "ENABLE RADAR");
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 40f), label))
		{
			ToggleRadar();
		}
		num += 50;
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 125f, 30f), "Select All Loots"))
		{
			showMushroomRadar = true;
			showOysterMushroomRadar = true;
			showButtonMushroomRadar = true;
			showPennyBunRadar = true;
			showShiitakeRadar = true;
			showTruffleRadar = true;
			showFiddleheadRadar = true;
			showTallMustardRadar = true;
			showBurdockRadar = true;
			showMustardGreensRadar = true;
			showBlueberryRadar = true;
			showRaspberryRadar = true;
			showStoneRadar = true;
			showOreRadar = true;
			showTreeRadar = true;
			showRareTreeRadar = true;
			showAppleTreeRadar = true;
			showOrangeTreeRadar = true;
			showBubbleRadar = true;
			showInsectRadar = true;
			showFishShadowRadar = true;
			showMeteorRadar = true;
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		if (DrawPrimaryActionButton(new Rect(155f, (float)num, 125f, 30f), "Clear All Loots"))
		{
			showMushroomRadar = false;
			showOysterMushroomRadar = false;
			showButtonMushroomRadar = false;
			showPennyBunRadar = false;
			showShiitakeRadar = false;
			showTruffleRadar = false;
			showFiddleheadRadar = false;
			showTallMustardRadar = false;
			showBurdockRadar = false;
			showMustardGreensRadar = false;
			showBlueberryRadar = false;
			showRaspberryRadar = false;
			showStoneRadar = false;
			showOreRadar = false;
			showTreeRadar = false;
			showRareTreeRadar = false;
			showAppleTreeRadar = false;
			showOrangeTreeRadar = false;
			showBubbleRadar = false;
			showInsectRadar = false;
			showFishShadowRadar = false;
			showMeteorRadar = false;
			CheckRadarAutoToggle();
			Cleanup();
		}
		num += 45;
		num = DrawRadarMushroomDropdown(num);
		num = DrawRadarBerriesDropdown(num);
		num = DrawRadarEventsDropdown(num);
		num = DrawRadarResourcesDropdown(num);
		num = DrawRadarTreesDropdown(num);
		num = DrawRadarMiscDropdown(num);
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 30f), "Force Refresh Scan") && isRadarActive)
		{
			RunRadar();
		}
		num += 40;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), "METEORITE ESP");
		num += 25;
		string label2 = (showMeteorESP ? "ESP: ENABLED" : "ESP: DISABLED");
		if (showMeteorESP ? DrawDangerActionButton(new Rect(20f, (float)num, 260f, 40f), label2) : DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 40f), label2))
		{
			showMeteorESP = !showMeteorESP;
		}
		num += 50;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Detected Meteors: {meteorList.Count}");
		num += 25;
		GUI.Label(new Rect(20f, (float)num, 260f, 40f), "Status: " + (showMeteorESP ? "Running" : "Idle"));
		num += 50;
		GUI.Label(new Rect(20f, (float)num, 260f, 120f), "  Credits: OG dll creator :)\n• breckdareck for ForagerRadar");
		return (float)num + 130f;
	}

	private int DrawRadarDropdownHeader(int y, string title, string summary, ref bool isOpen)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		GUI.Label(new Rect(20f, (float)y, 260f, 20f), "== " + title + " ==");
		y += 24;
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(20f, (float)y, 260f, 28f);
		GUI.Box(val, "", themeTopTabStyle ?? themePanelStyle ?? GUI.skin.box);
		DrawCardOutline(val);
		if (GUI.Button(val, "", GUIStyle.none))
		{
			bool flag = !isOpen;
			if (flag)
			{
				CloseAllRadarDropdowns();
			}
			isOpen = flag;
		}
		GUIStyle val2 = new GUIStyle(GUI.skin.label);
		val2.fontSize = 12;
		val2.fontStyle = (FontStyle)1;
		val2.alignment = (TextAnchor)3;
		val2.normal.textColor = new Color(uiTextR, uiTextG, uiTextB);
		GUIStyle val3 = new GUIStyle(GUI.skin.label);
		val3.fontSize = 12;
		val3.fontStyle = (FontStyle)1;
		val3.alignment = (TextAnchor)4;
		val3.normal.textColor = new Color(uiAccentR, uiAccentG, uiAccentB);
		GUI.Label(new Rect(((Rect)(ref val)).x + 10f, ((Rect)(ref val)).y + 1f, ((Rect)(ref val)).width - 32f, ((Rect)(ref val)).height - 2f), summary, val2);
		GUI.Label(new Rect(((Rect)(ref val)).xMax - 22f, ((Rect)(ref val)).y + 1f, 14f, ((Rect)(ref val)).height - 2f), isOpen ? "▲" : "▼", val3);
		y += 34;
		return y;
	}

	private void CloseAllRadarDropdowns()
	{
		radarMushroomsDropdownOpen = false;
		radarBerriesDropdownOpen = false;
		radarEventsDropdownOpen = false;
		radarResourcesDropdownOpen = false;
		radarTreesDropdownOpen = false;
		radarMiscDropdownOpen = false;
	}

	private int DrawRadarMushroomDropdown(int y)
	{
		string summary;
		if (showMushroomRadar)
		{
			summary = "All Mushrooms";
		}
		else
		{
			List<string> list = new List<string>();
			if (showOysterMushroomRadar)
			{
				list.Add("Oyster");
			}
			if (showButtonMushroomRadar)
			{
				list.Add("Button");
			}
			if (showPennyBunRadar)
			{
				list.Add("Penny Bun");
			}
			if (showShiitakeRadar)
			{
				list.Add("Shiitake");
			}
			if (showTruffleRadar)
			{
				list.Add("Black Truffle");
			}
			summary = GetRadarSelectionSummary(list);
		}
		y = DrawRadarDropdownHeader(y, "Mushrooms", summary, ref radarMushroomsDropdownOpen);
		if (!radarMushroomsDropdownOpen)
		{
			return y + 8;
		}
		bool flag = false;
		bool flag2 = DrawRadarDropdownOption(y, "All Mushrooms", showMushroomRadar);
		if (flag2 != showMushroomRadar)
		{
			showMushroomRadar = flag2;
			showOysterMushroomRadar = flag2;
			showButtonMushroomRadar = flag2;
			showPennyBunRadar = flag2;
			showShiitakeRadar = flag2;
			showTruffleRadar = flag2;
			flag = true;
		}
		y += 30;
		bool flag3 = DrawRadarDropdownOption(y, "Oyster Mushroom", showOysterMushroomRadar);
		if (flag3 != showOysterMushroomRadar)
		{
			showOysterMushroomRadar = flag3;
			flag = true;
		}
		y += 30;
		flag3 = DrawRadarDropdownOption(y, "Button Mushroom", showButtonMushroomRadar);
		if (flag3 != showButtonMushroomRadar)
		{
			showButtonMushroomRadar = flag3;
			flag = true;
		}
		y += 30;
		flag3 = DrawRadarDropdownOption(y, "Penny Bun", showPennyBunRadar);
		if (flag3 != showPennyBunRadar)
		{
			showPennyBunRadar = flag3;
			flag = true;
		}
		y += 30;
		flag3 = DrawRadarDropdownOption(y, "Shiitake", showShiitakeRadar);
		if (flag3 != showShiitakeRadar)
		{
			showShiitakeRadar = flag3;
			flag = true;
		}
		y += 30;
		flag3 = DrawRadarDropdownOption(y, "Black Truffle", showTruffleRadar);
		if (flag3 != showTruffleRadar)
		{
			showTruffleRadar = flag3;
			flag = true;
		}
		y += 30;
		if (flag)
		{
			showMushroomRadar = AreAllMushroomRadarsEnabled();
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return y + 8;
	}

	private int DrawRadarBerriesDropdown(int y)
	{
		List<string> list = new List<string>();
		if (showBlueberryRadar)
		{
			list.Add("Blueberries");
		}
		if (showRaspberryRadar)
		{
			list.Add("Raspberries");
		}
		string radarSelectionSummary = GetRadarSelectionSummary(list);
		y = DrawRadarDropdownHeader(y, "Berries", radarSelectionSummary, ref radarBerriesDropdownOpen);
		if (!radarBerriesDropdownOpen)
		{
			return y + 8;
		}
		bool flag = false;
		bool flag2 = DrawRadarDropdownOption(y, "Blueberries", showBlueberryRadar);
		if (flag2 != showBlueberryRadar)
		{
			showBlueberryRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Raspberries", showRaspberryRadar);
		if (flag2 != showRaspberryRadar)
		{
			showRaspberryRadar = flag2;
			flag = true;
		}
		y += 30;
		if (flag)
		{
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return y + 8;
	}

	private int DrawRadarEventsDropdown(int y)
	{
		List<string> list = new List<string>();
		if (showFiddleheadRadar)
		{
			list.Add("Fiddlehead");
		}
		if (showTallMustardRadar)
		{
			list.Add("Tall Mustard");
		}
		if (showBurdockRadar)
		{
			list.Add("Burdock");
		}
		if (showMustardGreensRadar)
		{
			list.Add("Mustard Greens");
		}
		string radarSelectionSummary = GetRadarSelectionSummary(list);
		y = DrawRadarDropdownHeader(y, "Events", radarSelectionSummary, ref radarEventsDropdownOpen);
		if (!radarEventsDropdownOpen)
		{
			return y + 8;
		}
		bool flag = false;
		bool flag2 = DrawRadarDropdownOption(y, "Fiddlehead", showFiddleheadRadar);
		if (flag2 != showFiddleheadRadar)
		{
			showFiddleheadRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Tall Mustard", showTallMustardRadar);
		if (flag2 != showTallMustardRadar)
		{
			showTallMustardRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Burdock", showBurdockRadar);
		if (flag2 != showBurdockRadar)
		{
			showBurdockRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Mustard Greens", showMustardGreensRadar);
		if (flag2 != showMustardGreensRadar)
		{
			showMustardGreensRadar = flag2;
			flag = true;
		}
		y += 30;
		if (flag)
		{
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return y + 8;
	}

	private int DrawRadarResourcesDropdown(int y)
	{
		List<string> list = new List<string>();
		if (showStoneRadar)
		{
			list.Add("Stones");
		}
		if (showOreRadar)
		{
			list.Add("Ores");
		}
		string radarSelectionSummary = GetRadarSelectionSummary(list);
		y = DrawRadarDropdownHeader(y, "Resources", radarSelectionSummary, ref radarResourcesDropdownOpen);
		if (!radarResourcesDropdownOpen)
		{
			return y + 8;
		}
		bool flag = false;
		bool flag2 = DrawRadarDropdownOption(y, "Stones", showStoneRadar);
		if (flag2 != showStoneRadar)
		{
			showStoneRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Ores", showOreRadar);
		if (flag2 != showOreRadar)
		{
			showOreRadar = flag2;
			flag = true;
		}
		y += 30;
		if (flag)
		{
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return y + 8;
	}

	private int DrawRadarTreesDropdown(int y)
	{
		List<string> list = new List<string>();
		if (showTreeRadar)
		{
			list.Add("Trees");
		}
		if (showRareTreeRadar)
		{
			list.Add("Rare Trees");
		}
		if (showAppleTreeRadar)
		{
			list.Add("Apple Trees");
		}
		if (showOrangeTreeRadar)
		{
			list.Add("Mandarin Trees");
		}
		string radarSelectionSummary = GetRadarSelectionSummary(list);
		y = DrawRadarDropdownHeader(y, "Trees", radarSelectionSummary, ref radarTreesDropdownOpen);
		if (!radarTreesDropdownOpen)
		{
			return y + 8;
		}
		bool flag = false;
		bool flag2 = DrawRadarDropdownOption(y, "Trees", showTreeRadar);
		if (flag2 != showTreeRadar)
		{
			showTreeRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Rare Trees", showRareTreeRadar);
		if (flag2 != showRareTreeRadar)
		{
			showRareTreeRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Apple Trees", showAppleTreeRadar);
		if (flag2 != showAppleTreeRadar)
		{
			showAppleTreeRadar = flag2;
			flag = true;
		}
		y += 30;
		flag2 = DrawRadarDropdownOption(y, "Mandarin Trees", showOrangeTreeRadar);
		if (flag2 != showOrangeTreeRadar)
		{
			showOrangeTreeRadar = flag2;
			flag = true;
		}
		y += 30;
		if (flag)
		{
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return y + 8;
	}

	private int DrawRadarMiscDropdown(int y)
	{
		List<string> list = new List<string>();
		if (showBubbleRadar)
		{
			list.Add("Bubbles");
		}
		if (showInsectRadar)
		{
			list.Add("Insects");
		}
		if (showFishShadowRadar)
		{
			list.Add("Fish Shadows");
		}
		if (showMeteorRadar)
		{
			list.Add("Meteors");
		}
		string radarSelectionSummary = GetRadarSelectionSummary(list);
		y = DrawRadarDropdownHeader(y, "Misc", radarSelectionSummary, ref radarMiscDropdownOpen);
		if (!radarMiscDropdownOpen)
		{
			return y + 8;
		}
		bool flag = false;
		bool flag2 = DrawRadarDropdownOption(y, "Bubbles", showBubbleRadar);
		if (flag2 != showBubbleRadar)
		{
			showBubbleRadar = flag2;
			flag = true;
		}
		y += 30;
		bool flag3 = showInsectRadar;
		flag2 = DrawRadarDropdownOption(y, "Insects", showInsectRadar);
		if (flag2 != flag3)
		{
			showInsectRadar = flag2;
			flag = true;
			if (!showInsectRadar)
			{
				RemoveTrackedMarkersByNameContains("p_insect_insect");
				RemoveTrackedMarkersByNameContains("p_insect_");
				RemoveTrackedMarkersByNameContains("insect");
			}
		}
		y += 30;
		bool flag4 = showFishShadowRadar;
		flag2 = DrawRadarDropdownOption(y, "Fish Shadows", showFishShadowRadar);
		if (flag2 != flag4)
		{
			showFishShadowRadar = flag2;
			flag = true;
			if (!showFishShadowRadar)
			{
				RemoveTrackedMarkersByNameContains("fishshadow");
				RemoveTrackedMarkersByNameContains("fish_shadow");
				RemoveTrackedMarkersByNameContains("p_fish");
			}
		}
		y += 30;
		bool flag5 = showMeteorRadar;
		flag2 = DrawRadarDropdownOption(y, "Meteors", showMeteorRadar);
		if (flag2 != flag5)
		{
			showMeteorRadar = flag2;
			flag = true;
			if (!showMeteorRadar)
			{
				RemoveTrackedMarkersByNameContains("p_rock_meteorite");
				RemoveTrackedMarkersByNameContains("meteorite");
			}
		}
		y += 30;
		if (flag)
		{
			CheckRadarAutoToggle();
			if (isRadarActive)
			{
				RunRadar();
			}
		}
		return y + 8;
	}

	private bool DrawRadarDropdownOption(int y, string label, bool selected)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Rect val = default(Rect);
		((Rect)(ref val))._002Ector(28f, (float)y, 252f, 26f);
		GUIStyle val2 = themeTopTabStyle ?? themePanelStyle ?? GUI.skin.box;
		GUIStyle val3 = themeTopTabActiveStyle ?? themePrimaryButtonStyle ?? GUI.skin.box;
		GUI.Box(val, "", selected ? val3 : val2);
		if (GUI.Button(val, "", GUIStyle.none))
		{
			return !selected;
		}
		GUIStyle val4 = new GUIStyle(GUI.skin.label);
		val4.fontSize = 12;
		val4.fontStyle = (FontStyle)1;
		val4.alignment = (TextAnchor)4;
		val4.normal.textColor = (Color)(selected ? Color.white : new Color(uiTextR, uiTextG, uiTextB));
		GUI.Label(val, label, val4);
		return selected;
	}

	private string GetRadarSelectionSummary(List<string> selected)
	{
		if (selected == null || selected.Count == 0)
		{
			return "None";
		}
		string text = string.Join(", ", selected.ToArray());
		if (text.Length <= 30)
		{
			return text;
		}
		return text.Substring(0, 27) + "...";
	}

	private void RemoveTrackedMarkersByNameContains(string targetNamePart)
	{
		if (string.IsNullOrEmpty(targetNamePart) || (Object)(object)radarContainer == (Object)null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			GameObject value = trackedObjectMarker.Value;
			if ((Object)(object)value == (Object)null || !((Object)value).name.StartsWith("TrackedMarker_"))
			{
				continue;
			}
			GameObject val = null;
			foreach (KeyValuePair<GameObject, GameObject> item in markerToTarget)
			{
				if ((Object)(object)item.Key == (Object)(object)value)
				{
					val = item.Value;
					break;
				}
			}
			if ((Object)(object)val != (Object)null && ((Object)val).name.ToLower().Contains(targetNamePart))
			{
				list.Add(value);
				list2.Add(trackedObjectMarker.Key);
			}
		}
		foreach (GameObject item2 in list)
		{
			markerToTarget.Remove(item2);
			Object.Destroy((Object)(object)item2);
		}
		foreach (int item3 in list2)
		{
			trackedObjectMarkers.Remove(item3);
		}
	}

	private bool IsLikelyWorldMiscTarget(GameObject obj)
	{
		if ((Object)(object)obj == (Object)null || !obj.activeInHierarchy)
		{
			return false;
		}
		if ((Object)(object)obj.GetComponent<Renderer>() != (Object)null)
		{
			return true;
		}
		return (Object)(object)obj.GetComponentInChildren<Renderer>(true) != (Object)null;
	}

	private bool ShouldTrackBubbleObject(string lowerName)
	{
		if (lowerName.Contains("p_bubble_bubble_"))
		{
			return lowerName.Contains("(clone)");
		}
		return false;
	}

	private bool ShouldTrackInsectObject(string lowerName)
	{
		if (lowerName.Contains("p_insect_insect"))
		{
			return lowerName.Contains("(clone)");
		}
		return false;
	}

	private bool ShouldTrackFishShadowObject(string lowerName)
	{
		if (lowerName.Contains("p_fish"))
		{
			return lowerName.Contains("(clone)");
		}
		return false;
	}

	private bool ShouldTrackMeteorObject(string lowerName)
	{
		if (!lowerName.StartsWith("p_rock_meteorite") && !lowerName.Contains("meteorite"))
		{
			return lowerName.Contains("meteor");
		}
		return true;
	}

	private void MarkNearestBlueberryCollected()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		Transform val = (((Object)(object)main != (Object)null) ? ((Component)main).transform : null);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Vector3 position = val.position;
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < blueberryPositions.Length; i++)
		{
			if ((!blueberryCooldowns.ContainsKey(i) || !(Time.unscaledTime < blueberryCooldowns[i])) && (!blueberryJustCollected.ContainsKey(i) || !(Time.unscaledTime < blueberryJustCollected[i])))
			{
				float num3 = Vector3.Distance(position, blueberryPositions[i]);
				if (num3 < num2 && num3 < 5f)
				{
					num2 = num3;
					num = i;
				}
			}
		}
		if (num != -1)
		{
			float unscaledTime = Time.unscaledTime;
			blueberryJustCollected[num] = unscaledTime + 4f;
			blueberryCooldowns[num] = unscaledTime + blueberryCooldownDuration;
			blueberryHideUntil[num] = unscaledTime + 4f + 10f;
		}
	}

	private void CheckManualBlueberryCollection()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		if ((Object)(object)val != (Object)null && val.activeInHierarchy)
		{
			Image component = val.GetComponent<Image>();
			if (!((Object)(object)component != (Object)null) || !((Object)(object)component.sprite != (Object)null) || !((Object)component.sprite).name.ToLower().Contains("interaction_8"))
			{
				return;
			}
			Button component2 = val.GetComponent<Button>();
			if ((Object)(object)component2 != (Object)null)
			{
				if (blueberryCollectListener == null)
				{
					blueberryCollectListener = MarkNearestBlueberryCollected;
				}
				((UnityEvent)component2.onClick).RemoveListener(UnityAction.op_Implicit(blueberryCollectListener));
				((UnityEvent)component2.onClick).AddListener(UnityAction.op_Implicit(blueberryCollectListener));
				lastBlueberryButton = component2;
			}
		}
		else
		{
			lastBlueberryButton = null;
		}
	}

	private void MarkNearestRaspberryCollected()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Camera main = Camera.main;
		Transform val = (((Object)(object)main != (Object)null) ? ((Component)main).transform : null);
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Vector3 position = val.position;
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < raspberryPositions.Length; i++)
		{
			if ((!raspberryCooldowns.ContainsKey(i) || !(Time.unscaledTime < raspberryCooldowns[i])) && (!raspberryJustCollected.ContainsKey(i) || !(Time.unscaledTime < raspberryJustCollected[i])))
			{
				float num3 = Vector3.Distance(position, raspberryPositions[i]);
				if (num3 < num2 && num3 < 5f)
				{
					num2 = num3;
					num = i;
				}
			}
		}
		if (num != -1)
		{
			float unscaledTime = Time.unscaledTime;
			raspberryJustCollected[num] = unscaledTime + 4f;
			raspberryCooldowns[num] = unscaledTime + raspberryCooldownDuration;
			raspberryHideUntil[num] = unscaledTime + 4f + 10f;
		}
	}

	private void CheckManualRaspberryCollection()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		if ((Object)(object)val != (Object)null && val.activeInHierarchy)
		{
			Image component = val.GetComponent<Image>();
			if (!((Object)(object)component != (Object)null) || !((Object)(object)component.sprite != (Object)null) || !((Object)component.sprite).name.ToLower().Contains("interaction_8"))
			{
				return;
			}
			Button component2 = val.GetComponent<Button>();
			if ((Object)(object)component2 != (Object)null)
			{
				if (raspberryCollectListener == null)
				{
					raspberryCollectListener = MarkNearestRaspberryCollected;
				}
				((UnityEvent)component2.onClick).RemoveListener(UnityAction.op_Implicit(raspberryCollectListener));
				((UnityEvent)component2.onClick).AddListener(UnityAction.op_Implicit(raspberryCollectListener));
				lastRaspberryButton = component2;
			}
		}
		else
		{
			lastRaspberryButton = null;
		}
	}

	private void CleanupExpiredCooldowns()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, float> blueberryCooldown in blueberryCooldowns)
		{
			if (Time.unscaledTime >= blueberryCooldown.Value)
			{
				list.Add(blueberryCooldown.Key);
			}
		}
		foreach (int item in list)
		{
			blueberryCooldowns.Remove(item);
			blueberryHideUntil.Remove(item);
			blueberryJustCollected.Remove(item);
			RunRadar();
		}
		list.Clear();
		foreach (KeyValuePair<int, float> raspberryCooldown in raspberryCooldowns)
		{
			if (Time.unscaledTime >= raspberryCooldown.Value)
			{
				list.Add(raspberryCooldown.Key);
			}
		}
		foreach (int item2 in list)
		{
			raspberryCooldowns.Remove(item2);
			raspberryHideUntil.Remove(item2);
			raspberryJustCollected.Remove(item2);
			RunRadar();
		}
	}

	private void RunAutoCollectLogic()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Image component = val.GetComponent<Image>();
		if ((Object)(object)component == (Object)null || (Object)(object)component.sprite == (Object)null)
		{
			return;
		}
		string spriteName = ((Object)component.sprite).name.ToLower();
		if (ShouldAutoCollectBySprite(spriteName))
		{
			Button component2 = val.GetComponent<Button>();
			if ((Object)(object)component2 != (Object)null && ((Selectable)component2).interactable)
			{
				((UnityEvent)component2.onClick).Invoke();
				autoCollectClickedSinceArrival = true;
				TryMarkNearestNodeCollectedFromPrompt();
				ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go");
			}
		}
	}

	private void TryMarkNearestNodeCollectedFromPrompt()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (TryGetLocalPlayerPosition(out var playerPos))
		{
			bool num = IsPromptButtonReady("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_mine@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
			bool flag = IsPromptButtonReady("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_chop@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
			if (num)
			{
				MarkNearestCooldownEntry(playerPos, new Vector3[2][] { RockPositions, OrePositions }, new Dictionary<int, float>[2] { rockCooldowns, oreCooldowns }, new Dictionary<int, float>[2] { rockHideUntil, oreHideUntil }, new float[2] { rockCooldownDuration, oreCooldownDuration }, new string[2] { "Stone", "Ore" }, new bool[2]
				{
					showStoneRadar || farmRocks,
					showOreRadar || farmOres
				});
			}
			if (flag)
			{
				MarkNearestCooldownEntry(playerPos, new Vector3[4][] { TreePositions, RareTreePositions, AppleTreePositions, OrangeTreePositions }, new Dictionary<int, float>[4] { treeCooldowns_res, rareTreeCooldowns_res, appleTreeCooldowns_res, orangeTreeCooldowns_res }, new Dictionary<int, float>[4] { treeHideUntil_res, rareTreeHideUntil_res, appleTreeHideUntil_res, orangeTreeHideUntil_res }, new float[4] { treeCooldownDuration_res, rareTreeCooldownDuration_res, appleTreeCooldownDuration_res, orangeTreeCooldownDuration_res }, new string[4] { "Tree", "Rare Tree", "Apple Tree", "Mandarin Tree" }, new bool[4]
				{
					showTreeRadar || farmTrees,
					showRareTreeRadar || farmRareTrees,
					showAppleTreeRadar || farmAppleTrees,
					showOrangeTreeRadar || farmOrangeTrees
				});
			}
		}
	}

	private bool TryGetLocalPlayerPosition(out Vector3 playerPos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		playerPos = Vector3.zero;
		try
		{
			GameObject val = FindPlayerRoot();
			if ((Object)(object)val != (Object)null)
			{
				playerPos = val.transform.position;
				return true;
			}
		}
		catch
		{
		}
		Camera main = Camera.main;
		if ((Object)(object)main != (Object)null)
		{
			playerPos = ((Component)main).transform.position;
			return true;
		}
		return false;
	}

	private bool IsPromptButtonReady(string path)
	{
		GameObject val = GameObject.Find(path);
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Button component = val.GetComponent<Button>();
		if ((Object)(object)component != (Object)null)
		{
			return ((Selectable)component).interactable;
		}
		return false;
	}

	private void MarkNearestCooldownEntry(Vector3 playerPos, Vector3[][] positionSets, Dictionary<int, float>[] cooldownSets, Dictionary<int, float>[] hideSets, float[] cooldownDurations, string[] labels, bool[] enabledSets)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		int num2 = -1;
		float num3 = 25f;
		for (int i = 0; i < positionSets.Length; i++)
		{
			if (!enabledSets[i])
			{
				continue;
			}
			int num4 = FindClosestItemIndexLocal(playerPos, positionSets[i]);
			if (num4 >= 0)
			{
				Vector3 val = positionSets[i][num4] - playerPos;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				if (sqrMagnitude < num3)
				{
					num3 = sqrMagnitude;
					num = i;
					num2 = num4;
				}
			}
		}
		if (num >= 0 && num2 >= 0)
		{
			float unscaledTime = Time.unscaledTime;
			cooldownSets[num][num2] = unscaledTime + cooldownDurations[num];
			hideSets[num][num2] = unscaledTime + 10f;
			MelonLogger.Msg($"[AutoFarm] {labels[num]} #{num2} marked collected; cooldown {cooldownDurations[num]:F1}s");
		}
	}

	private bool HasReadyAutoCollectPrompt()
	{
		string[] array = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_chop@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_mine@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn" };
		for (int i = 0; i < array.Length; i++)
		{
			if (IsReadyAutoCollectPromptButton(GameObject.Find(array[i])))
			{
				return true;
			}
		}
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)");
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Button[] array2 = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
				if (array2 != null)
				{
					Button[] array3 = array2;
					foreach (Button val2 in array3)
					{
						if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null))
						{
							string hierarchyPath = GetHierarchyPath(((Component)val2).transform);
							if (!string.IsNullOrEmpty(hierarchyPath) && hierarchyPath.Contains("/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn") && IsReadyAutoCollectPromptButton(((Component)val2).gameObject))
							{
								return true;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool HasAnyVisibleInteractPrompt()
	{
		string[] array = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_chop@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_mine@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn" };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject val = GameObject.Find(array[i]);
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Image component = val.GetComponent<Image>();
				if ((Object)(object)component != (Object)null && (Object)(object)component.sprite != (Object)null)
				{
					return true;
				}
			}
		}
		try
		{
			GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)");
			if ((Object)(object)val2 != (Object)null && val2.activeInHierarchy)
			{
				Image[] array2 = Il2CppArrayBase<Image>.op_Implicit(val2.GetComponentsInChildren<Image>(true));
				if (array2 != null)
				{
					Image[] array3 = array2;
					foreach (Image val3 in array3)
					{
						if (!((Object)(object)val3 == (Object)null) && !((Object)(object)((Component)val3).gameObject == (Object)null) && ((Component)val3).gameObject.activeInHierarchy && !((Object)(object)val3.sprite == (Object)null))
						{
							string hierarchyPath = GetHierarchyPath(((Component)val3).transform);
							if (!string.IsNullOrEmpty(hierarchyPath) && hierarchyPath.Contains("/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn"))
							{
								return true;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool IsReadyAutoCollectPromptButton(GameObject gameObject)
	{
		if ((Object)(object)gameObject == (Object)null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		Image component = gameObject.GetComponent<Image>();
		if ((Object)(object)component == (Object)null || (Object)(object)component.sprite == (Object)null)
		{
			return false;
		}
		string spriteName = ((Object)component.sprite).name.ToLowerInvariant();
		if (!ShouldAutoCollectBySprite(spriteName))
		{
			return false;
		}
		Button component2 = gameObject.GetComponent<Button>();
		if ((Object)(object)component2 != (Object)null)
		{
			return ((Selectable)component2).interactable;
		}
		return false;
	}

	private void DebugLogCurrentInteractSprite()
	{
		if (Time.unscaledTime < nextInteractSpriteDebugAt)
		{
			return;
		}
		nextInteractSpriteDebugAt = Time.unscaledTime + 0.2f;
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Image component = val.GetComponent<Image>();
		if (!((Object)(object)component == (Object)null) && !((Object)(object)component.sprite == (Object)null))
		{
			string text = ((Object)component.sprite).name ?? string.Empty;
			if (!string.IsNullOrEmpty(text) && !(text == lastLoggedInteractSpriteName))
			{
				lastLoggedInteractSpriteName = text;
				MelonLogger.Msg("[AutoCollectDebug] Interact sprite: " + text);
			}
		}
	}

	private bool ShouldAutoCollectBySprite(string spriteName)
	{
		if (string.IsNullOrEmpty(spriteName))
		{
			return false;
		}
		string text = spriteName.ToLowerInvariant();
		if (text.Contains("mushroom"))
		{
			return collectMushrooms;
		}
		if (text.Contains("interaction_8"))
		{
			string nearestRadarNodeLabel = GetNearestRadarNodeLabel(6f);
			if (!string.IsNullOrEmpty(nearestRadarNodeLabel) && (nearestRadarNodeLabel.Contains("Fiddlehead") || nearestRadarNodeLabel.Contains("Tall Mustard") || nearestRadarNodeLabel.Contains("Burdock") || nearestRadarNodeLabel.Contains("Mustard Greens")))
			{
				return collectEventResources;
			}
			return collectBerries;
		}
		if (text.Contains("wildvegetables"))
		{
			return collectEventResources;
		}
		return collectOther;
	}

	private string GetNearestRadarNodeLabel(float maxDistance)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)radarContainer == (Object)null)
		{
			return string.Empty;
		}
		GameObject player = GetPlayer();
		Vector3 val = (((Object)(object)player != (Object)null) ? player.transform.position : (((Object)(object)Camera.main != (Object)null) ? ((Component)Camera.main).transform.position : Vector3.zero));
		float num = maxDistance;
		string result = string.Empty;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			TextMesh componentInChildren = ((Component)child).gameObject.GetComponentInChildren<TextMesh>();
			if ((Object)(object)componentInChildren == (Object)null || string.IsNullOrEmpty(componentInChildren.text))
			{
				continue;
			}
			string text = componentInChildren.text;
			if (!text.Contains("[CD]"))
			{
				float num2 = Vector3.Distance(val, child.position);
				if (!(num2 > num))
				{
					string[] array = text.Split(new char[1] { '\n' }, StringSplitOptions.None);
					num = num2;
					result = ((array.Length != 0) ? array[0] : text);
				}
			}
		}
		return result;
	}

	private void RunAutoCookLogic()
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		if (!cookingCleanupMode && IsAddButtonVisible())
		{
			cookingCleanupMode = true;
			cookingPanelClosed = false;
		}
		Button[] array2;
		if (cookingCleanupMode)
		{
			if (!cookingPanelClosed)
			{
				GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
				if ((Object)(object)val != (Object)null)
				{
					string[] array = new string[6] { "back@w", "back@btn", "close@btn", "closeBtn@w", "BackBtn", "back_btn" };
					foreach (string text in array)
					{
						Transform val2 = val.transform.Find(text);
						if ((Object)(object)val2 == (Object)null)
						{
							array2 = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
							foreach (Button val3 in array2)
							{
								if (((Object)val3).name == text && ((Component)val3).gameObject.activeInHierarchy && ((Selectable)val3).interactable)
								{
									((UnityEvent)val3.onClick).Invoke();
									cookingPanelClosed = true;
									cookingPanelClosedTime = Time.unscaledTime;
									return;
								}
							}
						}
						else
						{
							Button component = ((Component)val2).GetComponent<Button>();
							if ((Object)(object)component != (Object)null && ((Component)val2).gameObject.activeInHierarchy)
							{
								((UnityEvent)component.onClick).Invoke();
								cookingPanelClosed = true;
								cookingPanelClosedTime = Time.unscaledTime;
								break;
							}
						}
					}
					return;
				}
				cookingPanelClosed = true;
				cookingPanelClosedTime = Time.unscaledTime;
			}
			if (!ClickCookingCleanup() && !(Time.unscaledTime - cookingPanelClosedTime < 15f))
			{
				cookingCleanupMode = false;
				cookingPanelClosed = false;
				autoCookEnabled = false;
				if (cookMoveKeyIndex >= 0)
				{
					TrySendMove(Vector2.zero);
					cookMoveKeyIndex = -1;
				}
			}
			return;
		}
		bool flag = false;
		GameObject val4 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn");
		if ((Object)(object)val4 != (Object)null)
		{
			Button component2 = val4.GetComponent<Button>();
			if ((Object)(object)component2 != (Object)null && val4.activeInHierarchy && ((Selectable)component2).interactable)
			{
				((UnityEvent)component2.onClick).Invoke();
				lastConfirmClickTime = Time.unscaledTime;
				flag = true;
			}
		}
		ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_danger@list/CommonIconForCookDanger(Clone)/root_visible@go/icon@img@btn");
		if (flag || !(Time.unscaledTime - lastConfirmClickTime > 5f))
		{
			return;
		}
		GameObject val5 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
		if (!((Object)(object)val5 != (Object)null))
		{
			return;
		}
		array2 = Il2CppArrayBase<Button>.op_Implicit(val5.GetComponentsInChildren<Button>(true));
		foreach (Button val6 in array2)
		{
			if (((Component)val6).gameObject.activeInHierarchy && ((Selectable)val6).interactable)
			{
				string text2 = ((Object)val6).name.ToLower();
				if (text2.Contains("confirm") || text2.Contains("queue") || text2.Contains("cook") || text2.Contains("start"))
				{
					((UnityEvent)val6.onClick).Invoke();
					lastConfirmClickTime = Time.unscaledTime;
					break;
				}
			}
		}
	}

	private bool IsAddButtonVisible()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/material@list");
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		for (int i = 0; i < val.transform.childCount; i++)
		{
			Transform val2 = val.transform.GetChild(i).Find("Root/cornerButton@frame/add@btn");
			if ((Object)(object)val2 != (Object)null && ((Component)val2).gameObject.activeInHierarchy)
			{
				return true;
			}
		}
		return false;
	}

	private void TrySendMove(Vector2 direction)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (!inputManagerSearched)
		{
			inputManagerSearched = true;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					Type[] types = assembly.GetTypes();
					foreach (Type type in types)
					{
						if (!(type.FullName == "Il2CppScriptsRefactory.BaseService.Input.InputManager"))
						{
							continue;
						}
						PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
						if (property != null)
						{
							cachedInputManager = property.GetValue(null);
						}
						MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
						foreach (MethodInfo methodInfo in methods)
						{
							if (methodInfo.Name == "SendMoveValueToControl" && methodInfo.GetParameters().Length == 2)
							{
								cachedSendMoveMethod = methodInfo;
							}
						}
						if (cachedSendMoveMethod != null && cachedInputManager != null)
						{
							break;
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}
		if (cachedSendMoveMethod == null || cachedInputManager == null)
		{
			return;
		}
		try
		{
			cachedSendMoveMethod.Invoke(cachedInputManager, new object[2] { 0u, direction });
		}
		catch (Exception)
		{
		}
	}

	private void UpdateCookMovement()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if ((!autoCookEnabled && !cookingCleanupMode) || !cookMovementEnabled)
		{
			if (cookMoveKeyIndex >= 0)
			{
				TrySendMove(Vector2.zero);
				cookMoveKeyIndex = -1;
			}
			return;
		}
		if (cookMoveKeyIndex < 0)
		{
			cookMoveKeyIndex = 0;
			cookMoveKeyStartTime = Time.unscaledTime;
		}
		if (Time.unscaledTime - cookMoveKeyStartTime >= 0.5f)
		{
			cookMoveKeyIndex = (cookMoveKeyIndex + 1) % cookMoveDirections.Length;
			cookMoveKeyStartTime = Time.unscaledTime;
		}
		TrySendMove(cookMoveDirections[cookMoveKeyIndex]);
	}

	private void ClickButtonIfExists(string path)
	{
		try
		{
			GameObject val = GameObject.Find(path);
			if (!((Object)(object)val == (Object)null))
			{
				Button component = val.GetComponent<Button>();
				if ((Object)(object)component != (Object)null && val.activeInHierarchy && ((Selectable)component).interactable)
				{
					((UnityEvent)component.onClick).Invoke();
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[ClickButtonIfExists] Error clicking path '" + path + "': " + ex.Message);
			lastAutoCookException = ex.Message;
		}
	}

	private bool ClickCookingCleanup()
	{
		bool result = false;
		bool flag = false;
		string[] array = new string[3] { "ui_common_btn_close", "ui_common_close", "btn_close" };
		cookImageScanBuffer.Clear();
		CollectImagesFromPath("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)", cookImageScanBuffer);
		CollectImagesFromPath("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list", cookImageScanBuffer);
		CollectImagesFromPath("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_danger@list", cookImageScanBuffer);
		if (cookImageScanBuffer.Count == 0)
		{
			return false;
		}
		foreach (Image item in cookImageScanBuffer)
		{
			if (!((Object)(object)item == (Object)null) && !((Object)(object)item.sprite == (Object)null) && ((Component)item).gameObject.activeInHierarchy && ((Object)item.sprite).name.Contains("ui_cooking_icon_time01"))
			{
				flag = true;
			}
		}
		foreach (Image item2 in cookImageScanBuffer)
		{
			if ((Object)(object)item2 == (Object)null || (Object)(object)item2.sprite == (Object)null || !((Component)item2).gameObject.activeInHierarchy)
			{
				continue;
			}
			string name = ((Object)item2.sprite).name;
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (name.Contains(value))
				{
					Button val = ((Component)item2).GetComponent<Button>();
					if ((Object)(object)val == (Object)null)
					{
						val = ((Component)item2).GetComponentInParent<Button>();
					}
					if ((Object)(object)val != (Object)null && ((Selectable)val).interactable)
					{
						((UnityEvent)val.onClick).Invoke();
						return true;
					}
				}
			}
		}
		if (!flag)
		{
			foreach (Image item3 in cookImageScanBuffer)
			{
				if ((Object)(object)item3 == (Object)null || (Object)(object)item3.sprite == (Object)null || !((Component)item3).gameObject.activeInHierarchy)
				{
					continue;
				}
				string name2 = ((Object)item3.sprite).name;
				if (name2.Contains("ui_dynamic_interaction_900"))
				{
					result = true;
					Button val2 = ((Component)item3).GetComponent<Button>();
					if ((Object)(object)val2 == (Object)null)
					{
						val2 = ((Component)item3).GetComponentInParent<Button>();
					}
					if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable)
					{
						((UnityEvent)val2.onClick).Invoke();
					}
				}
				else if (name2.Contains("ui_dynamic_interaction_902"))
				{
					result = true;
					Button val3 = ((Component)item3).GetComponent<Button>();
					if ((Object)(object)val3 == (Object)null)
					{
						val3 = ((Component)item3).GetComponentInParent<Button>();
					}
					if ((Object)(object)val3 != (Object)null && ((Selectable)val3).interactable)
					{
						((UnityEvent)val3.onClick).Invoke();
					}
				}
				else if (name2.Contains("ui_cooking_icon_time01"))
				{
					result = true;
				}
			}
		}
		return result;
	}

	private bool ClickCookingCleanupThrottled(float interval)
	{
		if (Time.unscaledTime < nextCookingCleanupScanAt)
		{
			return lastCookingCleanupResult;
		}
		lastCookingCleanupResult = ClickCookingCleanup();
		nextCookingCleanupScanAt = Time.unscaledTime + Mathf.Max(0.05f, interval);
		return lastCookingCleanupResult;
	}

	private void CollectImagesFromPath(string path, List<Image> target)
	{
		GameObject val = GameObject.Find(path);
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Image[] array = Il2CppArrayBase<Image>.op_Implicit(val.GetComponentsInChildren<Image>(true));
		if (array == null || array.Length == 0)
		{
			return;
		}
		foreach (Image val2 in array)
		{
			if ((Object)(object)val2 != (Object)null)
			{
				target.Add(val2);
			}
		}
	}

	private bool IsCurrentCookTimerActive()
	{
		string currentCookInteractSpriteName = GetCurrentCookInteractSpriteName();
		if (string.IsNullOrEmpty(currentCookInteractSpriteName))
		{
			return false;
		}
		int num;
		if (!currentCookInteractSpriteName.Contains("ui_cooking_icon_time") && !currentCookInteractSpriteName.Contains("cooking_icon_time") && !currentCookInteractSpriteName.Contains("icon_time") && !currentCookInteractSpriteName.Contains("timer"))
		{
			num = (currentCookInteractSpriteName.Contains("clock") ? 1 : 0);
			if (num == 0)
			{
				goto IL_0061;
			}
		}
		else
		{
			num = 1;
		}
		lastCookingTimerSeenAt = Time.unscaledTime;
		goto IL_0061;
		IL_0061:
		return (byte)num != 0;
	}

	private bool IsCurrentCookTakeoutReady()
	{
		string currentCookInteractSpriteName = GetCurrentCookInteractSpriteName();
		if (string.IsNullOrEmpty(currentCookInteractSpriteName))
		{
			return false;
		}
		if (!currentCookInteractSpriteName.Contains("ui_dynamic_interaction_902"))
		{
			return currentCookInteractSpriteName.Contains("heart");
		}
		return true;
	}

	private string GetCurrentCookInteractSpriteName()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return string.Empty;
		}
		Image component = val.GetComponent<Image>();
		if ((Object)(object)component == (Object)null || (Object)(object)component.sprite == (Object)null)
		{
			return string.Empty;
		}
		return ((Object)component.sprite).name.ToLowerInvariant();
	}

	private void ClickCookInteractSafely()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Image component = val.GetComponent<Image>();
		if ((Object)(object)component == (Object)null || (Object)(object)component.sprite == (Object)null)
		{
			return;
		}
		string text = ((Object)component.sprite).name.ToLowerInvariant();
		if (text.Contains("ui_cooking_icon_time") || text.Contains("cooking_icon_time") || text.Contains("icon_time") || text.Contains("timer") || text.Contains("clock"))
		{
			lastCookingTimerSeenAt = Time.unscaledTime;
		}
		else
		{
			if (IsCookPanelOpen() || text.Contains("ui_dynamic_interaction_902") || text.Contains("heart"))
			{
				return;
			}
			bool num = text.Contains("ui_dynamic_interaction_902");
			bool flag = Time.unscaledTime - lastCookingTimerSeenAt < GetCookTakeoutSafetyDelay();
			if (!(num && flag))
			{
				Button component2 = val.GetComponent<Button>();
				if ((Object)(object)component2 != (Object)null && ((Selectable)component2).interactable)
				{
					((UnityEvent)component2.onClick).Invoke();
				}
			}
		}
	}

	private void ClickCookPanelCloseIfOpen()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
		if (array == null)
		{
			return;
		}
		Button[] array2 = array;
		foreach (Button val2 in array2)
		{
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy && ((Selectable)val2).interactable)
			{
				string text = ((Object)val2).name.ToLowerInvariant();
				if (text.Contains("close") || text.Contains("back") || text.Contains("exit") || text.Contains("return"))
				{
					((UnityEvent)val2.onClick).Invoke();
					break;
				}
			}
		}
	}

	private bool IsToolboxOpen()
	{
		return IsToolsPanelOpen();
	}

	private bool IsToolsPanelOpen()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/ToolsPanel(Clone)");
		if ((Object)(object)val != (Object)null)
		{
			return val.activeInHierarchy;
		}
		return false;
	}

	public void StartToolEquipRequest(int toolType)
	{
		pendingToolEquipType = toolType;
		pendingToolEquipUntil = Time.time + 3f;
		nextToolEquipAttemptAt = Time.time;
		ProcessPendingToolEquipRequest();
	}

	private void ProcessPendingToolEquipRequest()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (pendingToolEquipType == 0)
		{
			return;
		}
		if (Time.time > pendingToolEquipUntil)
		{
			pendingToolEquipType = 0;
		}
		else if (!(Time.time < nextToolEquipAttemptAt))
		{
			nextToolEquipAttemptAt = Time.time + 0.2f;
			string text;
			string[] spriteNeedles;
			if (pendingToolEquipType == 1)
			{
				text = "Axe";
				spriteNeedles = new string[2] { "axe_axe001", "axe" };
			}
			else if (pendingToolEquipType == 2)
			{
				text = "Net";
				spriteNeedles = new string[4] { "net_net001", "catchingnet", "bugnet", "net" };
			}
			else
			{
				text = "Fishing Rod";
				spriteNeedles = new string[4] { "rod_rod001", "fishingrod", "fishing_rod", "rod" };
			}
			if (TryEquipStatusBarItemBySpriteAny(spriteNeedles))
			{
				MelonLogger.Msg("[Tools] Equip click sent from status bar for " + text);
				AddMenuNotification("Equip click: " + text, new Color(0.45f, 1f, 0.55f));
				pendingToolEquipType = 0;
			}
			else if (!IsToolsPanelOpen())
			{
				ClickButtonIfExistsWithParent("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go/handable@btn@ani");
			}
			else if (TryEquipToolboxItemBySpriteAny(spriteNeedles))
			{
				MelonLogger.Msg("[Tools] Equip click sent for " + text);
				AddMenuNotification("Equip click: " + text, new Color(0.45f, 1f, 0.55f));
				CloseToolboxIfOpen();
				pendingToolEquipType = 0;
			}
		}
	}

	private bool TryEquipToolboxItemBySpriteAny(string[] spriteNeedles)
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/ToolsPanel(Clone)");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Image[] array = Il2CppArrayBase<Image>.op_Implicit(val.GetComponentsInChildren<Image>(true));
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Image[] array2 = array;
		foreach (Image val2 in array2)
		{
			if ((Object)(object)val2 == (Object)null || (Object)(object)val2.sprite == (Object)null || !((Component)val2).gameObject.activeInHierarchy)
			{
				continue;
			}
			string text = ((Object)val2.sprite).name.ToLowerInvariant();
			bool flag = false;
			foreach (string text2 in spriteNeedles)
			{
				if (!string.IsNullOrEmpty(text2) && text.Contains(text2.ToLowerInvariant()))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Button val3 = ((Component)val2).GetComponent<Button>();
				if ((Object)(object)val3 == (Object)null)
				{
					val3 = ((Component)val2).GetComponentInParent<Button>();
				}
				if ((Object)(object)val3 != (Object)null && ((Selectable)val3).interactable && ((Component)val3).gameObject.activeInHierarchy)
				{
					((UnityEvent)val3.onClick).Invoke();
					return true;
				}
			}
		}
		return false;
	}

	private bool TryEquipStatusBarItemBySpriteAny(string[] spriteNeedles)
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Image[] array = Il2CppArrayBase<Image>.op_Implicit(val.GetComponentsInChildren<Image>(true));
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Image[] array2 = array;
		foreach (Image val2 in array2)
		{
			if ((Object)(object)val2 == (Object)null || (Object)(object)val2.sprite == (Object)null || !((Component)val2).gameObject.activeInHierarchy)
			{
				continue;
			}
			string text = ((Object)val2.sprite).name.ToLowerInvariant();
			bool flag = false;
			foreach (string text2 in spriteNeedles)
			{
				if (!string.IsNullOrEmpty(text2) && text.Contains(text2.ToLowerInvariant()))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Button val3 = ((Component)val2).GetComponent<Button>();
				if ((Object)(object)val3 == (Object)null)
				{
					val3 = ((Component)val2).GetComponentInParent<Button>();
				}
				if ((Object)(object)val3 != (Object)null && ((Selectable)val3).interactable && ((Component)val3).gameObject.activeInHierarchy)
				{
					((UnityEvent)val3.onClick).Invoke();
					return true;
				}
			}
		}
		return false;
	}

	private string GetHierarchyPath(Transform transform)
	{
		if ((Object)(object)transform == (Object)null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		Transform val = transform;
		while ((Object)(object)val != (Object)null)
		{
			list.Add(((Object)val).name);
			val = val.parent;
		}
		list.Reverse();
		return string.Join("/", list.ToArray());
	}

	private bool IsSelectedToolInUse()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/ToolsPanel(Clone)/content/infoBar/layout/equiped@go");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Text val2 = val.GetComponent<Text>();
		if ((Object)(object)val2 == (Object)null)
		{
			val2 = val.GetComponentInChildren<Text>(true);
		}
		if ((Object)(object)val2 == (Object)null || string.IsNullOrEmpty(val2.text))
		{
			return true;
		}
		string text = val2.text.Trim().ToLowerInvariant();
		if (!text.Contains("in use"))
		{
			return text.Contains("equipped");
		}
		return true;
	}

	private bool ClickButtonIfExistsWithParent(string path)
	{
		GameObject val = GameObject.Find(path);
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Button val2 = val.GetComponent<Button>();
		if ((Object)(object)val2 == (Object)null)
		{
			val2 = val.GetComponentInParent<Button>();
		}
		if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable && ((Component)val2).gameObject.activeInHierarchy)
		{
			((UnityEvent)val2.onClick).Invoke();
			return true;
		}
		return false;
	}

	private void CloseToolboxIfOpen()
	{
		if (ClickButtonIfExistsWithParent("GameApp/startup_root(Clone)/XDUIRoot/Full/ToolsPanel(Clone)/back@w/title/back/back@btn"))
		{
			return;
		}
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go/toolbox@w@go");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
		if (array != null)
		{
			Button[] array2 = array;
			foreach (Button val2 in array2)
			{
				if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy && ((Selectable)val2).interactable)
				{
					string text = ((Object)val2).name.ToLowerInvariant();
					if (text.Contains("close") || text.Contains("back") || text.Contains("exit") || text.Contains("return"))
					{
						((UnityEvent)val2.onClick).Invoke();
						return;
					}
				}
			}
		}
		if (!ClickButtonIfExistsWithParent("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go/toolbox@w@go/handable_detail@go/handable_detail@btn"))
		{
			ClickButtonIfExistsWithParent("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/bottom_right_layout@go/handable_bar@go/handable@btn@ani");
		}
	}

	private void StartTreeFarm()
	{
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		if (autoFarmActive)
		{
			autoFarmActive = false;
			autoFarmEnabled = false;
			farmState = AutoFarmState.Idle;
			autoFarmStatus = "READY";
		}
		treeFarmEnabled = true;
		treeFarmState = TreeFarmState.EquipAxe;
		treeFarmCurrentIndex = Mathf.Clamp(treeFarmCurrentIndex, 0, Math.Max(0, treeFarmPoints.Count - 1));
		treeFarmChopSent = 0;
		treeFarmNextActionAt = Time.time;
		treeFarmStatus = "Equipping Axe...";
		StartToolEquipRequest(1);
		if (treeFarmUseHardcoded)
		{
			treeFarmPoints.Clear();
			Vector3[] treePositions = TreePositions;
			foreach (Vector3 pos in treePositions)
			{
				treeFarmPoints.Add(new TreeFarmPatrolPoint(pos, Quaternion.identity));
			}
			treePositions = RareTreePositions;
			foreach (Vector3 pos2 in treePositions)
			{
				treeFarmPoints.Add(new TreeFarmPatrolPoint(pos2, Quaternion.identity));
			}
			treePositions = AppleTreePositions;
			foreach (Vector3 pos3 in treePositions)
			{
				treeFarmPoints.Add(new TreeFarmPatrolPoint(pos3, Quaternion.identity));
			}
			treePositions = OrangeTreePositions;
			foreach (Vector3 pos4 in treePositions)
			{
				treeFarmPoints.Add(new TreeFarmPatrolPoint(pos4, Quaternion.identity));
			}
			int num = treeFarmPoints.Count;
			while (num > 1)
			{
				num--;
				int index = instanceRng.Next(num + 1);
				TreeFarmPatrolPoint value = treeFarmPoints[index];
				treeFarmPoints[index] = treeFarmPoints[num];
				treeFarmPoints[num] = value;
			}
			treeFarmCurrentIndex = 0;
			AddMenuNotification($"Tree farm points populated ({treeFarmPoints.Count})", new Color(0.45f, 1f, 0.55f));
		}
		AddMenuNotification("Tree Farm enabled", new Color(0.45f, 1f, 0.55f));
	}

	private void ToggleResourceFarm()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		autoResourceFarmEnabled = !autoResourceFarmEnabled;
		if (autoResourceFarmEnabled)
		{
			MelonLogger.Msg("[ResourceFarm] ENABLED! Make sure you're holding an axe/pickaxe!");
			ResetResourceFarmState();
			int num = GetAutoResourceFarmAutoStopSeconds();
			if (autoResourceFarmAutoStopEnabled && num > 0)
			{
				autoResourceFarmAutoStopAt = Time.unscaledTime + (float)num;
				AddMenuNotification("Resource Farm auto-stop set: " + FormatDurationHms(num), new Color(0.55f, 0.88f, 1f));
			}
			else
			{
				autoResourceFarmAutoStopAt = -1f;
			}
		}
		else
		{
			MelonLogger.Msg("[ResourceFarm] DISABLED!");
			ResetResourceFarmState();
			resourceJustArrived = false;
			SimulateFKeyHeld = false;
			SimulateFKeyDown = false;
			SimulateFKeyUp = false;
			fKeySimFrame = 0;
			autoResourceFarmAutoStopAt = -1f;
		}
	}

	private void ResetResourceFarmState()
	{
		hasResourceStartPosition = false;
		currentResourceMarkerIndex = 0;
		isResourceReturningToStart = false;
		visitedResourceMarkerIndices.Clear();
		resourceMarkersNeedShuffle = true;
	}

	public void ResetAllCooldowns()
	{
		rockCooldowns.Clear();
		rockHideUntil.Clear();
		oreCooldowns.Clear();
		oreHideUntil.Clear();
		treeCooldowns.Clear();
		treeHideUntil.Clear();
		rareTreeCooldowns.Clear();
		rareTreeHideUntil.Clear();
		appleTreeCooldowns.Clear();
		appleTreeHideUntil.Clear();
		orangeTreeCooldowns.Clear();
		orangeTreeHideUntil.Clear();
		resourceMarkersNeedShuffle = true;
		visitedResourceMarkerIndices.Clear();
		MelonLogger.Msg("[ResourceFarm] All cooldowns reset!");
	}

	public void OnTeleportArrivedResource()
	{
		isResourceFarmTeleport = false;
		resourceJustArrived = true;
		resourceArrivalTime = Time.unscaledTime;
		MelonLogger.Msg($"[ResourceFarm] Arrived! Will press F for {resourceClickDuration}s (after {resourceArrivalDelay}s delay)");
	}

	public void UpdateResourceFarm()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (!autoResourceFarmEnabled)
		{
			return;
		}
		UpdateResourceMarkerPositions();
		if (autoResourceFarmAutoStopEnabled && autoResourceFarmAutoStopAt > 0f && Time.unscaledTime >= autoResourceFarmAutoStopAt)
		{
			MelonLogger.Msg("[ResourceFarm] Auto-stop timer reached. Stopping resource farm.");
			AddMenuNotification("Resource Farm auto-stopped", new Color(0.9f, 0.55f, 0.55f));
			autoResourceFarmEnabled = false;
			ResetResourceFarmState();
			resourceJustArrived = false;
			SimulateFKeyHeld = false;
			SimulateFKeyDown = false;
			SimulateFKeyUp = false;
			fKeySimFrame = 0;
			autoResourceFarmAutoStopAt = -1f;
			return;
		}
		if (!OverridePlayerPosition && !resourceJustArrived && Time.unscaledTime - lastResourceTeleportTime > resourceTeleportCooldown && resourceMarkerPositions.Count > 0)
		{
			if (Time.time < resourceRepairPauseUntil)
			{
				return;
			}
			TeleportToNextResource();
			lastResourceTeleportTime = Time.unscaledTime;
		}
		if (resourceJustArrived)
		{
			float num = Time.unscaledTime - resourceArrivalTime;
			if (num > resourceClickDuration)
			{
				resourceJustArrived = false;
				SimulateFKeyHeld = false;
				SimulateFKeyDown = false;
				SimulateFKeyUp = false;
				fKeySimFrame = 0;
				GameObject val = FindPlayerRoot();
				if ((Object)(object)val != (Object)null)
				{
					MarkResourceCollected(val.transform.position);
				}
				MelonLogger.Msg("[ResourceFarm] Done pressing F, ready for next resource");
			}
			else
			{
				if (!(num > resourceArrivalDelay))
				{
					return;
				}
				if (!IsGatherWidgetVisible())
				{
					autoFarmStatus = "Waiting for gather UI...";
					return;
				}
				fKeySimFrame++;
				int num2 = fKeySimFrame % 6;
				if (num2 == 0)
				{
					SimulateFKeyDown = true;
					SimulateFKeyHeld = true;
					SimulateFKeyUp = false;
					resourceClickCount++;
				}
				else if (num2 <= 3)
				{
					SimulateFKeyDown = false;
					SimulateFKeyHeld = true;
					SimulateFKeyUp = false;
				}
				else if (num2 == 4)
				{
					SimulateFKeyDown = false;
					SimulateFKeyHeld = false;
					SimulateFKeyUp = true;
				}
				else
				{
					SimulateFKeyDown = false;
					SimulateFKeyHeld = false;
					SimulateFKeyUp = false;
				}
				DirectClickInteractButton();
			}
		}
		else if (SimulateFKeyHeld || SimulateFKeyDown)
		{
			SimulateFKeyHeld = false;
			SimulateFKeyDown = false;
			SimulateFKeyUp = false;
			fKeySimFrame = 0;
		}
	}

	private void TeleportToNextResource()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (resourceMarkerPositions.Count == 0 || OverridePlayerPosition)
		{
			return;
		}
		GameObject val = FindPlayerRoot();
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Warning("[ResourceFarm] Cannot find player!");
			return;
		}
		Vector3 position = val.transform.position;
		if (!hasResourceStartPosition)
		{
			resourceStartPosition = position;
			hasResourceStartPosition = true;
		}
		Vector3 targetPos;
		if (isResourceReturningToStart)
		{
			targetPos = resourceStartPosition;
			isResourceReturningToStart = false;
			visitedResourceMarkerIndices.Clear();
			resourceMarkersNeedShuffle = true;
			currentResourceMarkerIndex = -1;
			MelonLogger.Msg("[ResourceFarm] Returning to start position...");
		}
		else
		{
			List<int> list = new List<int>();
			for (int i = 0; i < resourceMarkerPositions.Count; i++)
			{
				if (!visitedResourceMarkerIndices.Contains(i))
				{
					list.Add(i);
				}
			}
			if (list.Count == 0)
			{
				isResourceReturningToStart = true;
				visitedResourceMarkerIndices.Clear();
				resourceMarkersNeedShuffle = true;
				currentResourceMarkerIndex = -1;
				MelonLogger.Msg($"[ResourceFarm] All {resourceMarkerPositions.Count} resources visited! Returning to start...");
				return;
			}
			int index = instanceRng.Next(0, list.Count);
			int num = list[index];
			visitedResourceMarkerIndices.Add(num);
			currentResourceMarkerIndex = num;
			targetPos = resourceMarkerPositions[num];
			MelonLogger.Msg($"[ResourceFarm] Teleporting to resource {visitedResourceMarkerIndices.Count}/{resourceMarkerPositions.Count} (index:{num})");
		}
		isResourceFarmTeleport = true;
		TeleportToLocation(targetPos);
		teleportFramesRemaining = 10;
	}

	private bool IsGatherWidgetVisible()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/middle_center_layout@go/gather@go/GatherSelectWidget(Clone)");
			return (Object)(object)val != (Object)null && val.activeInHierarchy;
		}
		catch
		{
			return false;
		}
	}

	private void UpdateResourceMarkerPositions()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		resourceMarkerBuffer.Clear();
		float time = Time.time;
		if (farmRocks)
		{
			for (int i = 0; i < RockPositions.Length; i++)
			{
				if ((!rockCooldowns.TryGetValue(i, out var value) || !(value > time)) && (!rockHideUntil.TryGetValue(i, out var value2) || !(value2 > time)))
				{
					resourceMarkerBuffer.Add(RockPositions[i]);
				}
			}
		}
		if (farmOres)
		{
			for (int j = 0; j < OrePositions.Length; j++)
			{
				if ((!oreCooldowns.TryGetValue(j, out var value3) || !(value3 > time)) && (!oreHideUntil.TryGetValue(j, out var value4) || !(value4 > time)))
				{
					resourceMarkerBuffer.Add(OrePositions[j]);
				}
			}
		}
		if (farmTrees)
		{
			for (int k = 0; k < TreePositions.Length; k++)
			{
				if ((!treeCooldowns_res.TryGetValue(k, out var value5) || !(value5 > time)) && (!treeHideUntil_res.TryGetValue(k, out var value6) || !(value6 > time)))
				{
					resourceMarkerBuffer.Add(TreePositions[k]);
				}
			}
		}
		if (farmRareTrees)
		{
			for (int l = 0; l < RareTreePositions.Length; l++)
			{
				if ((!rareTreeCooldowns_res.TryGetValue(l, out var value7) || !(value7 > time)) && (!rareTreeHideUntil_res.TryGetValue(l, out var value8) || !(value8 > time)))
				{
					resourceMarkerBuffer.Add(RareTreePositions[l]);
				}
			}
		}
		if (farmAppleTrees)
		{
			for (int m = 0; m < AppleTreePositions.Length; m++)
			{
				if ((!appleTreeCooldowns_res.TryGetValue(m, out var value9) || !(value9 > time)) && (!appleTreeHideUntil_res.TryGetValue(m, out var value10) || !(value10 > time)))
				{
					resourceMarkerBuffer.Add(AppleTreePositions[m]);
				}
			}
		}
		if (farmOrangeTrees)
		{
			for (int n = 0; n < OrangeTreePositions.Length; n++)
			{
				if ((!orangeTreeCooldowns_res.TryGetValue(n, out var value11) || !(value11 > time)) && (!orangeTreeHideUntil_res.TryGetValue(n, out var value12) || !(value12 > time)))
				{
					resourceMarkerBuffer.Add(OrangeTreePositions[n]);
				}
			}
		}
		if (resourceMarkerBuffer.Count != lastResourceMarkerCount || resourceMarkersNeedShuffle)
		{
			resourceMarkerPositions.Clear();
			resourceMarkerPositions.AddRange(resourceMarkerBuffer);
			lastResourceMarkerCount = resourceMarkerPositions.Count;
			int num = resourceMarkerPositions.Count;
			while (num > 1)
			{
				num--;
				int index = instanceRng.Next(num + 1);
				Vector3 value13 = resourceMarkerPositions[index];
				resourceMarkerPositions[index] = resourceMarkerPositions[num];
				resourceMarkerPositions[num] = value13;
			}
			if (resourceMarkerPositions.Count > 0 && currentResourceMarkerIndex <= 0)
			{
				currentResourceMarkerIndex = instanceRng.Next(0, resourceMarkerPositions.Count) - 1;
			}
			resourceMarkersNeedShuffle = false;
			visitedResourceMarkerIndices.Clear();
			MelonLogger.Msg($"[ResourceFarm] Shuffled markers: {resourceMarkerPositions.Count} available");
		}
	}

	public int GetResourceAvailableCount(Dictionary<int, float> cooldowns, int total)
	{
		int num = 0;
		float time = Time.time;
		for (int i = 0; i < total; i++)
		{
			if (!cooldowns.TryGetValue(i, out var value) || !(value > time))
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalAvailableResources()
	{
		return GetResourceAvailableCount(rockCooldowns, RockPositions.Length) + GetResourceAvailableCount(oreCooldowns, OrePositions.Length) + GetResourceAvailableCount(treeCooldowns_res, TreePositions.Length) + GetResourceAvailableCount(rareTreeCooldowns_res, RareTreePositions.Length) + GetResourceAvailableCount(appleTreeCooldowns_res, AppleTreePositions.Length) + GetResourceAvailableCount(orangeTreeCooldowns_res, OrangeTreePositions.Length);
	}

	public string GetResourceFarmStatus()
	{
		if (!autoResourceFarmEnabled)
		{
			return "DISABLED";
		}
		if (resourceJustArrived)
		{
			return "GATHERING...";
		}
		if (isResourceFarmTeleport)
		{
			return "TELEPORTING...";
		}
		return "IDLE";
	}

	private void MarkResourceCollected(Vector3 playerPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		float num = 10f;
		if (farmRocks)
		{
			int num2 = FindClosestItemIndexLocal(playerPos, RockPositions);
			if (num2 >= 0)
			{
				rockCooldowns[num2] = Time.time + rockCooldownDuration;
				rockHideUntil[num2] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Rock #{num2} collected, cooldown {rockCooldownDuration}s");
			}
		}
		if (farmOres)
		{
			int num3 = FindClosestItemIndexLocal(playerPos, OrePositions);
			if (num3 >= 0)
			{
				oreCooldowns[num3] = Time.time + oreCooldownDuration;
				oreHideUntil[num3] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Ore #{num3} collected, cooldown {oreCooldownDuration}s");
			}
		}
		if (farmTrees)
		{
			int num4 = FindClosestItemIndexLocal(playerPos, TreePositions);
			if (num4 >= 0)
			{
				treeCooldowns_res[num4] = Time.time + treeCooldownDuration_res;
				treeHideUntil_res[num4] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Tree #{num4} collected, cooldown {treeCooldownDuration_res}s");
			}
		}
		if (farmRareTrees)
		{
			int num5 = FindClosestItemIndexLocal(playerPos, RareTreePositions);
			if (num5 >= 0)
			{
				rareTreeCooldowns_res[num5] = Time.time + rareTreeCooldownDuration_res;
				rareTreeHideUntil_res[num5] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Rare Tree #{num5} collected, cooldown {rareTreeCooldownDuration_res}s");
			}
		}
		if (farmAppleTrees)
		{
			int num6 = FindClosestItemIndexLocal(playerPos, AppleTreePositions);
			if (num6 >= 0)
			{
				appleTreeCooldowns_res[num6] = Time.time + appleTreeCooldownDuration_res;
				appleTreeHideUntil_res[num6] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Apple Tree #{num6} collected, cooldown {appleTreeCooldownDuration_res}s");
			}
		}
		if (farmOrangeTrees)
		{
			int num7 = FindClosestItemIndexLocal(playerPos, OrangeTreePositions);
			if (num7 >= 0)
			{
				orangeTreeCooldowns_res[num7] = Time.time + orangeTreeCooldownDuration_res;
				orangeTreeHideUntil_res[num7] = Time.time + num;
				MelonLogger.Msg($"[ResourceFarm] Mandarin Tree #{num7} collected, cooldown {orangeTreeCooldownDuration_res}s");
			}
		}
	}

	private EventSystem EnsureGameplayEventSystemAvailable()
	{
		try
		{
			EventSystem current = EventSystem.current;
			EventSystem val = (((Object)(object)blockedEventSystem != (Object)null) ? blockedEventSystem : current);
			if ((Object)(object)val != (Object)null && !((Behaviour)val).enabled)
			{
				((Behaviour)val).enabled = true;
			}
			if ((Object)(object)val != (Object)null)
			{
				val.sendNavigationEvents = true;
			}
			return val;
		}
		catch
		{
			return EventSystem.current;
		}
	}

	private void SyncNearbyLiveResourceCooldowns()
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (!isRadarActive && !autoFarmActive && !autoResourceFarmEnabled && !auraFarmEnabled)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < nextLiveResourceCooldownSyncAt)
		{
			return;
		}
		nextLiveResourceCooldownSyncAt = unscaledTime + liveResourceCooldownSyncInterval;
		if (!ResolveAuraFarmRuntimeMethods())
		{
			return;
		}
		if (!CollectAuraOwnerTargets(auraOwnerTargetBuffer))
		{
			auraOwnerTargetBuffer.Clear();
		}
		TryCollectAuraOwnerTargetsViaSphereQuery(auraOwnerTargetBuffer);
		object auraInteractSystemInstance = GetAuraInteractSystemInstance();
		TryCollectAuraOwnerTargetsViaCylinderScan(auraInteractSystemInstance, auraOwnerTargetBuffer);
		if (auraOwnerTargetBuffer.Count == 0)
		{
			return;
		}
		long nowUnixMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		foreach (uint item in auraOwnerTargetBuffer)
		{
			object obj = TryGetAuraOwnerEntity(item);
			if (obj != null)
			{
				object obj2 = TryGetAuraEntityComponent(obj, auraCollectableObjectComponentType);
				if (obj2 != null && TryGetAuraEntityPosition(obj, out var position) && TryReadLiveCollectableCooldown(obj2, out var coldEndTimeMs, out var availableNum, out var resTypeName))
				{
					ApplyLiveResourceCooldownByPosition(position, coldEndTimeMs, availableNum, resTypeName, nowUnixMs, unscaledTime);
				}
			}
		}
	}

	private bool TryReadLiveCollectableCooldown(object collectableObject, out long coldEndTimeMs, out int availableNum, out string resTypeName)
	{
		coldEndTimeMs = 0L;
		availableNum = -1;
		resTypeName = string.Empty;
		if (collectableObject == null)
		{
			return false;
		}
		try
		{
			Type type = collectableObject.GetType();
			PropertyInfo propertyQuiet = GetPropertyQuiet(type, "coldEndTime");
			if (propertyQuiet != null)
			{
				object value = propertyQuiet.GetValue(collectableObject, null);
				if (value is long)
				{
					coldEndTimeMs = (long)value;
				}
				else if (value is int)
				{
					coldEndTimeMs = (int)value;
				}
			}
			PropertyInfo propertyQuiet2 = GetPropertyQuiet(type, "maxComboCount");
			if (propertyQuiet2 != null)
			{
				object value2 = propertyQuiet2.GetValue(collectableObject, null);
				if (value2 is int)
				{
					availableNum = (int)value2;
				}
			}
			object obj = null;
			if (auraCollectableObjectResTypeField != null)
			{
				obj = auraCollectableObjectResTypeField.GetValue(collectableObject);
			}
			else if (auraCollectableObjectResTypeProperty != null)
			{
				obj = auraCollectableObjectResTypeProperty.GetValue(collectableObject, null);
			}
			resTypeName = ((obj != null) ? (obj.ToString() ?? string.Empty) : string.Empty);
			FieldInfo fieldQuiet = GetFieldQuiet(type, "_componentData");
			if (fieldQuiet != null)
			{
				object value3 = fieldQuiet.GetValue(collectableObject);
				if (value3 != null)
				{
					Type type2 = value3.GetType();
					if (coldEndTimeMs <= 0)
					{
						FieldInfo fieldQuiet2 = GetFieldQuiet(type2, "coldEndTime");
						object obj2 = ((fieldQuiet2 != null) ? fieldQuiet2.GetValue(value3) : null);
						if (obj2 is long)
						{
							coldEndTimeMs = (long)obj2;
						}
					}
					if (availableNum < 0)
					{
						FieldInfo fieldQuiet3 = GetFieldQuiet(type2, "availableNum");
						object obj3 = ((fieldQuiet3 != null) ? fieldQuiet3.GetValue(value3) : null);
						if (obj3 is int)
						{
							availableNum = (int)obj3;
						}
					}
				}
			}
			return coldEndTimeMs > 0 || availableNum >= 0 || !string.IsNullOrEmpty(resTypeName);
		}
		catch
		{
			return false;
		}
	}

	private void ApplyLiveResourceCooldownByPosition(Vector3 entityPosition, long coldEndTimeMs, int availableNum, string resTypeName, long nowUnixMs, float nowUnscaled)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		bool flag = coldEndTimeMs > nowUnixMs;
		bool flag2 = resTypeName.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) >= 0;
		bool flag3 = resTypeName.IndexOf("Stone", StringComparison.OrdinalIgnoreCase) >= 0 || resTypeName.IndexOf("Meteroite", StringComparison.OrdinalIgnoreCase) >= 0 || resTypeName.IndexOf("Meteor", StringComparison.OrdinalIgnoreCase) >= 0;
		if (!flag2 && !flag3)
		{
			AuraTargetKind auraTargetKindFromPosition = GetAuraTargetKindFromPosition(entityPosition);
			flag2 = auraTargetKindFromPosition == AuraTargetKind.Tree;
			flag3 = auraTargetKindFromPosition == AuraTargetKind.Stone;
		}
		if (!flag2 && !flag3)
		{
			return;
		}
		Dictionary<int, float> bestCooldowns = null;
		int bestIndex = -1;
		float bestSqr = 25f;
		if (flag2)
		{
			TrySelectNearestCooldownEntry(entityPosition, TreePositions, treeCooldowns_res, ref bestCooldowns, ref bestIndex, ref bestSqr);
			TrySelectNearestCooldownEntry(entityPosition, RareTreePositions, rareTreeCooldowns_res, ref bestCooldowns, ref bestIndex, ref bestSqr);
			TrySelectNearestCooldownEntry(entityPosition, AppleTreePositions, appleTreeCooldowns_res, ref bestCooldowns, ref bestIndex, ref bestSqr);
			TrySelectNearestCooldownEntry(entityPosition, OrangeTreePositions, orangeTreeCooldowns_res, ref bestCooldowns, ref bestIndex, ref bestSqr);
		}
		else if (flag3)
		{
			TrySelectNearestCooldownEntry(entityPosition, RockPositions, rockCooldowns, ref bestCooldowns, ref bestIndex, ref bestSqr);
			TrySelectNearestCooldownEntry(entityPosition, OrePositions, oreCooldowns, ref bestCooldowns, ref bestIndex, ref bestSqr);
		}
		if (bestCooldowns != null && bestIndex >= 0)
		{
			if (flag)
			{
				float num = Math.Max(0f, (float)(coldEndTimeMs - nowUnixMs) / 1000f);
				bestCooldowns[bestIndex] = nowUnscaled + num;
			}
			else if (availableNum != 0)
			{
				bestCooldowns.Remove(bestIndex);
			}
		}
	}

	private void TrySelectNearestCooldownEntry(Vector3 entityPosition, Vector3[] candidates, Dictionary<int, float> cooldowns, ref Dictionary<int, float> bestCooldowns, ref int bestIndex, ref float bestSqr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int num = FindClosestItemIndexLocal(entityPosition, candidates);
		if (num >= 0)
		{
			Vector3 val = candidates[num] - entityPosition;
			float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
			if (!(sqrMagnitude >= bestSqr))
			{
				bestSqr = sqrMagnitude;
				bestIndex = num;
				bestCooldowns = cooldowns;
			}
		}
	}

	private void StopTreeFarm(string reason = "Idle")
	{
		treeFarmEnabled = false;
		treeFarmState = TreeFarmState.Idle;
		treeFarmChopSent = 0;
		treeFarmStatus = reason;
		CloseToolboxIfOpen();
		pendingToolEquipType = 0;
	}

	private void RunTreeFarmLogic()
	{
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		if (awaitingSwingConfirm)
		{
			try
			{
				bool flag = false;
				if (!flag)
				{
					GameObject val = GameObject.Find(swingButtonPath);
					if ((Object)(object)val != (Object)null)
					{
						Button component = val.GetComponent<Button>();
						if ((((Object)(object)component != (Object)null) ? ((Selectable)component).interactable : val.activeInHierarchy) != swingConfirmStartBtnInteract)
						{
							flag = true;
							MelonLogger.Msg("[TreeFarm] Swing confirmed by button interactable change (async)");
						}
					}
				}
				if (flag)
				{
					treeFarmChopSent++;
					treeFarmNoPromptAttempts = 0;
					awaitingSwingConfirm = false;
					treeFarmStatus = $"Chopping {treeFarmChopSent}/{treeFarmChopPressCount}...";
					treeFarmNextActionAt = Time.time + treeFarmChopPressGap;
					return;
				}
				if (Time.time > swingConfirmDeadline)
				{
					awaitingSwingConfirm = false;
					treeFarmNoPromptAttempts++;
					treeFarmNextActionAt = Time.time + 0.15f;
					MelonLogger.Msg("[TreeFarm] Swing confirmation timed out (async)");
					return;
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Msg("[TreeFarm] Async confirm error: " + ex.Message);
				awaitingSwingConfirm = false;
			}
		}
		if (!treeFarmEnabled)
		{
			return;
		}
		if (treeFarmPoints.Count == 0)
		{
			StopTreeFarm("No points");
		}
		else
		{
			if (Time.time < treeFarmNextActionAt)
			{
				return;
			}
			switch (treeFarmState)
			{
			case TreeFarmState.EquipAxe:
				StartToolEquipRequest(1);
				treeFarmStatus = "Waiting after axe equip...";
				treeFarmState = TreeFarmState.WaitAfterEquip;
				treeFarmNextActionAt = Time.time + 2f;
				break;
			case TreeFarmState.WaitAfterEquip:
				treeFarmState = TreeFarmState.TeleportToPoint;
				treeFarmNextActionAt = Time.time;
				break;
			case TreeFarmState.TeleportToPoint:
			{
				if (treeFarmCurrentIndex < 0 || treeFarmCurrentIndex >= treeFarmPoints.Count)
				{
					treeFarmCurrentIndex = 0;
				}
				TreeFarmPatrolPoint treeFarmPatrolPoint = treeFarmPoints[treeFarmCurrentIndex];
				Vector3 val2 = treeFarmPatrolPoint.Position.ToVector3();
				Quaternion targetRot = treeFarmPatrolPoint.Rotation.ToQuaternion();
				if (treeFarmUseHardcoded)
				{
					int num = 0;
					bool flag2 = false;
					while (num < treeFarmPoints.Count)
					{
						Vector3 playerPos = treeFarmPoints[treeFarmCurrentIndex].Position.ToVector3();
						int num2 = FindClosestItemIndexLocal(playerPos, TreePositions);
						if (num2 >= 0 && treeCooldowns.TryGetValue(num2, out var value) && value > Time.time)
						{
							treeFarmCurrentIndex++;
							if (treeFarmCurrentIndex >= treeFarmPoints.Count)
							{
								treeFarmCurrentIndex = 0;
							}
							num++;
							continue;
						}
						int num3 = FindClosestItemIndexLocal(playerPos, RareTreePositions);
						if (num3 >= 0 && rareTreeCooldowns.TryGetValue(num3, out var value2) && value2 > Time.time)
						{
							treeFarmCurrentIndex++;
							if (treeFarmCurrentIndex >= treeFarmPoints.Count)
							{
								treeFarmCurrentIndex = 0;
							}
							num++;
							continue;
						}
						int num4 = FindClosestItemIndexLocal(playerPos, AppleTreePositions);
						if (num4 >= 0 && appleTreeCooldowns.TryGetValue(num4, out var value3) && value3 > Time.time)
						{
							treeFarmCurrentIndex++;
							if (treeFarmCurrentIndex >= treeFarmPoints.Count)
							{
								treeFarmCurrentIndex = 0;
							}
							num++;
							continue;
						}
						int num5 = FindClosestItemIndexLocal(playerPos, OrangeTreePositions);
						if (num5 >= 0 && orangeTreeCooldowns.TryGetValue(num5, out var value4) && value4 > Time.time)
						{
							treeFarmCurrentIndex++;
							if (treeFarmCurrentIndex >= treeFarmPoints.Count)
							{
								treeFarmCurrentIndex = 0;
							}
							num++;
							continue;
						}
						flag2 = true;
						break;
					}
					if (!flag2)
					{
						StopTreeFarm("No available tree positions");
						break;
					}
					TreeFarmPatrolPoint treeFarmPatrolPoint2 = treeFarmPoints[treeFarmCurrentIndex];
					val2 = treeFarmPatrolPoint2.Position.ToVector3();
					targetRot = treeFarmPatrolPoint2.Rotation.ToQuaternion();
				}
				MelonLogger.Msg($"[TreeFarm] Teleporting to point {treeFarmCurrentIndex + 1}/{treeFarmPoints.Count} at {val2}");
				TeleportToLocation(val2, targetRot);
				treeFarmStatus = $"Teleported to tree point {treeFarmCurrentIndex + 1}/{treeFarmPoints.Count}";
				treeFarmState = TreeFarmState.WaitAfterTeleport;
				treeFarmNextActionAt = Time.time + treeFarmArrivalDelay;
				break;
			}
			case TreeFarmState.WaitAfterTeleport:
			{
				GameObject val6 = GameObject.Find("p_player_skeleton(Clone)");
				if ((Object)(object)val6 != (Object)null)
				{
					Vector3 position = val6.transform.position;
					MelonLogger.Msg($"[TreeFarm] After teleport, current position: {position}");
				}
				treeFarmChopSent = 0;
				treeFarmNoPromptAttempts = 0;
				treeFarmState = TreeFarmState.ChopAtPoint;
				treeFarmNextActionAt = Time.time;
				break;
			}
			case TreeFarmState.ChopAtPoint:
			{
				bool flag3 = false;
				if (Time.time - lastAutoSwingTime >= swingCooldown)
				{
					bool flag4 = false;
					if (PerformAutoSwing())
					{
						flag4 = true;
						lastAutoSwingTime = Time.time;
						awaitingSwingConfirm = true;
						swingConfirmDeadline = Time.time + 0.9f;
						swingConfirmStartAnimHash = 0;
						GameObject val3 = GameObject.Find(swingButtonPath);
						if ((Object)(object)val3 != (Object)null)
						{
							Button component2 = val3.GetComponent<Button>();
							swingConfirmStartBtnInteract = (((Object)(object)component2 != (Object)null) ? ((Selectable)component2).interactable : val3.activeInHierarchy);
						}
					}
					else if (TryClickInteractPrompt())
					{
						flag4 = true;
						lastAutoSwingTime = Time.time;
						awaitingSwingConfirm = true;
						swingConfirmDeadline = Time.time + 0.9f;
						swingConfirmStartAnimHash = 0;
						GameObject val4 = GameObject.Find(swingButtonPath);
						if ((Object)(object)val4 != (Object)null)
						{
							Button component3 = val4.GetComponent<Button>();
							swingConfirmStartBtnInteract = (((Object)(object)component3 != (Object)null) ? ((Selectable)component3).interactable : val4.activeInHierarchy);
						}
					}
					if (!flag4)
					{
						treeFarmNoPromptAttempts++;
					}
					else if (!flag3)
					{
						treeFarmNoPromptAttempts++;
					}
				}
				MelonLogger.Msg($"[TreeFarm] Chop attempt {treeFarmChopSent}/{treeFarmChopPressCount} - Success: {flag3}, NoPromptAttempts: {treeFarmNoPromptAttempts}");
				treeFarmStatus = (flag3 ? $"Chopping {treeFarmChopSent}/{treeFarmChopPressCount}..." : "Waiting for chop prompt...");
				if (treeFarmChopSent >= Math.Max(1, treeFarmChopPressCount))
				{
					MelonLogger.Msg($"[TreeFarm] Finished chopping at point {treeFarmCurrentIndex + 1}, moving to next");
					if (treeFarmUseHardcoded)
					{
						try
						{
							GameObject val5 = GameObject.Find("p_player_skeleton(Clone)");
							if ((Object)(object)val5 != (Object)null)
							{
								MarkTreeCollected(val5.transform.position);
							}
						}
						catch (Exception ex2)
						{
							MelonLogger.Msg("[TreeFarm] MarkTreeCollected error: " + ex2.Message);
						}
					}
					treeFarmState = TreeFarmState.WaitNextPoint;
					treeFarmNextActionAt = Time.time + treeFarmNextLocationWait;
				}
				else if (treeFarmNoPromptAttempts >= 20)
				{
					MelonLogger.Msg($"[TreeFarm] No chop action after 20 attempts at point {treeFarmCurrentIndex + 1}, skipping");
					treeFarmStatus = "No chop action, skipping point...";
					treeFarmState = TreeFarmState.WaitNextPoint;
					treeFarmNextActionAt = Time.time + 0.3f;
				}
				else
				{
					treeFarmNextActionAt = Time.time + (flag3 ? treeFarmChopPressGap : 0.15f);
				}
				break;
			}
			case TreeFarmState.WaitNextPoint:
				treeFarmCurrentIndex++;
				if (treeFarmCurrentIndex >= treeFarmPoints.Count)
				{
					treeFarmCurrentIndex = 0;
				}
				treeFarmState = TreeFarmState.TeleportToPoint;
				treeFarmNextActionAt = Time.time;
				treeFarmStatus = "Moving to next point...";
				break;
			}
		}
	}

	private int FindClosestItemIndexLocal(Vector3 playerPos, Vector3[] positions)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		float num = 25f;
		for (int i = 0; i < positions.Length; i++)
		{
			Vector3 val = positions[i] - playerPos;
			float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = i;
			}
		}
		return result;
	}

	private void MarkTreeCollected(Vector3 playerPos)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		float num = treeHideDelay;
		int num2 = FindClosestItemIndexLocal(playerPos, TreePositions);
		if (num2 >= 0)
		{
			treeCooldowns[num2] = Time.time + treeCooldownDuration;
			treeHideUntil[num2] = Time.time + num;
			MelonLogger.Msg($"[TreeFarm] Tree #{num2} collected, cooldown {treeCooldownDuration}s");
		}
		int num3 = FindClosestItemIndexLocal(playerPos, RareTreePositions);
		if (num3 >= 0)
		{
			rareTreeCooldowns[num3] = Time.time + rareTreeCooldownDuration;
			rareTreeHideUntil[num3] = Time.time + num;
			MelonLogger.Msg($"[TreeFarm] Rare Tree #{num3} collected, cooldown {rareTreeCooldownDuration}s");
		}
		int num4 = FindClosestItemIndexLocal(playerPos, AppleTreePositions);
		if (num4 >= 0)
		{
			appleTreeCooldowns[num4] = Time.time + appleTreeCooldownDuration;
			appleTreeHideUntil[num4] = Time.time + num;
			MelonLogger.Msg($"[TreeFarm] Apple Tree #{num4} collected, cooldown {appleTreeCooldownDuration}s");
		}
		int num5 = FindClosestItemIndexLocal(playerPos, OrangeTreePositions);
		if (num5 >= 0)
		{
			orangeTreeCooldowns[num5] = Time.time + orangeTreeCooldownDuration;
			orangeTreeHideUntil[num5] = Time.time + num;
			MelonLogger.Msg($"[TreeFarm] Mandarin Tree #{num5} collected, cooldown {orangeTreeCooldownDuration}s");
		}
	}

	private bool IsHoldingTool()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)");
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				MelonLogger.Msg("[TreeFarm] IsHoldingTool: Status panel not found or not active");
				return false;
			}
			Image[] array = Il2CppArrayBase<Image>.op_Implicit(val.GetComponentsInChildren<Image>(true));
			if (array == null || array.Length == 0)
			{
				MelonLogger.Msg("[TreeFarm] IsHoldingTool: No images in status panel");
				return false;
			}
			Image[] array2 = array;
			foreach (Image val2 in array2)
			{
				if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy)
				{
					string hierarchyPath = GetHierarchyPath(((Component)val2).transform);
					if (!string.IsNullOrEmpty(hierarchyPath) && hierarchyPath.Contains("/CommonIconForTool(Clone)/") && hierarchyPath.Contains("/icon@img@btn"))
					{
						MelonLogger.Msg("[TreeFarm] IsHoldingTool: Found tool image at " + hierarchyPath);
						return true;
					}
				}
			}
			MelonLogger.Msg("[TreeFarm] IsHoldingTool: No tool images found");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[TreeFarm] IsHoldingTool error: " + ex.Message);
		}
		return false;
	}

	private void WithdrawHeldTools()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)");
			if (!((Object)(object)val != (Object)null) || !val.activeInHierarchy)
			{
				return;
			}
			Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
			if (array == null || array.Length == 0)
			{
				return;
			}
			Button[] array2 = array;
			foreach (Button val2 in array2)
			{
				if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy && ((Selectable)val2).interactable)
				{
					string hierarchyPath = GetHierarchyPath(((Component)val2).transform);
					if (!string.IsNullOrEmpty(hierarchyPath) && hierarchyPath.Contains("/CommonIconForTool(Clone)/") && hierarchyPath.Contains("/icon@img@btn"))
					{
						((UnityEvent)val2.onClick).Invoke();
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	private bool TryClickInteractPrompt()
	{
		try
		{
			string[] array = new string[3] { "GatherSelectWidget", "skill_main_hold@go@w", "main_joy@go@w" };
			foreach (string text in array)
			{
				if (TryActivateTriggerByName(text))
				{
					MelonLogger.Msg("[TreeFarm] Activated trigger '" + text + "'");
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[TreeFarm] Trigger scan error: " + ex.Message);
		}
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)");
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Button[] array2 = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
				if (array2 != null && array2.Length != 0)
				{
					Button[] array3 = array2;
					foreach (Button val2 in array3)
					{
						if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy && ((Selectable)val2).interactable)
						{
							string hierarchyPath = GetHierarchyPath(((Component)val2).transform);
							if (!string.IsNullOrEmpty(hierarchyPath) && hierarchyPath.Contains("/tracking_common@list/IconsBarWidget(Clone)/") && hierarchyPath.Contains("/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn"))
							{
								MelonLogger.Msg("[TreeFarm] Found interact button in tracking panel, clicking");
								((UnityEvent)val2.onClick).Invoke();
								return true;
							}
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Msg("[TreeFarm] Error searching tracking panel: " + ex2.Message);
		}
		if (ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn"))
		{
			MelonLogger.Msg("[TreeFarm] Clicked interact button via path");
			return true;
		}
		if (ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_sand_swing@go@w/root_visible@go/swing@btn"))
		{
			MelonLogger.Msg("[TreeFarm] Clicked swing button for interaction");
			return true;
		}
		MelonLogger.Msg("[TreeFarm] No UI trigger found, sending F key");
		SendFMessage();
		return true;
	}

	private bool TryActivateTriggerByName(string partialName)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		if ((Object)(object)EventSystem.current == (Object)null)
		{
			MelonLogger.Msg("[Trigger] EventSystem.current is null; cannot activate UI triggers.");
			return false;
		}
		try
		{
			foreach (GameObject item in Object.FindObjectsOfType<GameObject>())
			{
				if ((Object)(object)item == (Object)null || !item.activeInHierarchy || ((Object)item).name == null || !((Object)item).name.Contains(partialName))
				{
					continue;
				}
				MelonLogger.Msg("[Trigger] Found object matching '" + partialName + "': " + ((Object)item).name + " - attempting activation");
				Button val = item.GetComponent<Button>();
				if ((Object)(object)val == (Object)null)
				{
					val = item.GetComponentInParent<Button>();
				}
				if ((Object)(object)val != (Object)null && ((Selectable)val).interactable && ((Component)val).gameObject.activeInHierarchy)
				{
					try
					{
						((UnityEvent)val.onClick).Invoke();
					}
					catch
					{
					}
					return true;
				}
				PointerEventData val2 = new PointerEventData(EventSystem.current);
				ExecuteEvents.Execute<IPointerEnterHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerEnterHandler);
				ExecuteEvents.Execute<IPointerDownHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute<IPointerUpHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerUpHandler);
				ExecuteEvents.Execute<IPointerClickHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerClickHandler);
				ExecuteEvents.Execute<IBeginDragHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.beginDragHandler);
				return true;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[Trigger] Error activating '" + partialName + "': " + ex.Message);
		}
		return false;
	}

	private bool CanHarvestTree()
	{
		return true;
	}

	private bool PerformAutoSwing()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		try
		{
			foreach (GameObject item in Object.FindObjectsOfType<GameObject>())
			{
				if ((Object)(object)item == (Object)null || !item.activeInHierarchy || string.IsNullOrEmpty(((Object)item).name))
				{
					continue;
				}
				string text = ((Object)item).name.ToLowerInvariant();
				if (!text.Contains("main_joy@go@w") && !text.Contains("skill_main_hold@go@w") && !text.Contains("gatherselectwidget"))
				{
					continue;
				}
				MelonLogger.Msg("[TreeFarm] PerformAutoSwing found trigger object: " + ((Object)item).name);
				Button val = item.GetComponent<Button>();
				if ((Object)(object)val == (Object)null)
				{
					val = item.GetComponentInParent<Button>();
				}
				if ((Object)(object)val != (Object)null && ((Selectable)val).interactable && ((Component)val).gameObject.activeInHierarchy)
				{
					try
					{
						((UnityEvent)val.onClick).Invoke();
					}
					catch
					{
					}
					return true;
				}
				if ((Object)(object)EventSystem.current != (Object)null)
				{
					PointerEventData val2 = new PointerEventData(EventSystem.current);
					ExecuteEvents.Execute<IPointerEnterHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerEnterHandler);
					ExecuteEvents.Execute<IPointerDownHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute<IPointerUpHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerUpHandler);
					ExecuteEvents.Execute<IPointerClickHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.pointerClickHandler);
					ExecuteEvents.Execute<IBeginDragHandler>(item, (BaseEventData)(object)val2, ExecuteEvents.beginDragHandler);
					return true;
				}
			}
			if (ClickButtonIfExistsReturn(swingButtonPath))
			{
				MelonLogger.Msg("[TreeFarm] Performed fallback swing by clicking swing button");
				return true;
			}
			MelonLogger.Msg("[TreeFarm] No UI trigger — sending F key as fallback");
			SendFMessage();
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[TreeFarm] PerformAutoSwing error: " + ex.Message);
		}
		return false;
	}

	private bool IsCookPanelOpen()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
		if ((Object)(object)val != (Object)null)
		{
			return val.activeInHierarchy;
		}
		return false;
	}

	private void ClickCookRefreshButtonIfAvailable()
	{
		if (Time.unscaledTime - lastCookRefreshClickAt < 0.2f)
		{
			return;
		}
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return;
		}
		Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
		if (array == null || array.Length == 0)
		{
			return;
		}
		Button[] array2 = array;
		foreach (Button val2 in array2)
		{
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy && ((Object)val2).name.ToLowerInvariant().Contains("refresh@btn") && ((Selectable)val2).interactable)
			{
				((UnityEvent)val2.onClick).Invoke();
				lastCookRefreshClickAt = Time.unscaledTime;
				break;
			}
		}
	}

	private void ClickCookConfirmButtonIfAvailable()
	{
		if (!(Time.unscaledTime - lastCookConfirmClickAt < 0.3f) && !IsCurrentCookTimerActive() && ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)/AniRoot@queueanimation/detail@t/btnBar@go/confirm@swapbtn"))
		{
			lastCookConfirmClickAt = Time.unscaledTime;
		}
	}

	private void ClickCookDangerButtonIfAvailable()
	{
		if (!(Time.unscaledTime - lastCookRefreshClickAt < 0.3f) && ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_danger@list/CommonIconForCookDanger(Clone)/root_visible@go/icon@img@btn"))
		{
			lastCookRefreshClickAt = Time.unscaledTime;
		}
	}

	private bool ClickButtonIfExistsReturn(string path)
	{
		GameObject val = GameObject.Find(path);
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Button val2 = ResolveClickableButton(val);
		if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable)
		{
			((UnityEvent)val2.onClick).Invoke();
			return true;
		}
		return SimulateClick(val);
	}

	private Button ResolveClickableButton(GameObject target)
	{
		if ((Object)(object)target == (Object)null)
		{
			return null;
		}
		try
		{
			Button component = target.GetComponent<Button>();
			if ((Object)(object)component != (Object)null)
			{
				return component;
			}
			Button componentInChildren = target.GetComponentInChildren<Button>(true);
			if ((Object)(object)componentInChildren != (Object)null)
			{
				return componentInChildren;
			}
			Button componentInParent = target.GetComponentInParent<Button>();
			if ((Object)(object)componentInParent != (Object)null)
			{
				return componentInParent;
			}
			Transform[] array = (Transform[])(object)new Transform[3]
			{
				target.transform,
				target.transform.parent,
				((Object)(object)target.transform.parent != (Object)null) ? target.transform.parent.parent : null
			};
			foreach (Transform val in array)
			{
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				Component[] array2 = Il2CppArrayBase<Component>.op_Implicit(((Component)val).GetComponents<Component>());
				foreach (Component val2 in array2)
				{
					if ((Object)(object)val2 == (Object)null)
					{
						continue;
					}
					Type type = ((object)val2).GetType();
					PropertyInfo property = type.GetProperty("unityComponent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (property != null && typeof(Button).IsAssignableFrom(property.PropertyType))
					{
						object value = property.GetValue(val2, null);
						Button val3 = (Button)((value is Button) ? value : null);
						if ((Object)(object)val3 != (Object)null)
						{
							return val3;
						}
					}
					FieldInfo field = type.GetField("unityComponent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null && typeof(Button).IsAssignableFrom(field.FieldType))
					{
						object value2 = field.GetValue(val2);
						Button val4 = (Button)((value2 is Button) ? value2 : null);
						if ((Object)(object)val4 != (Object)null)
						{
							return val4;
						}
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private bool IsLoginPanelActive()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)");
		if ((Object)(object)val != (Object)null)
		{
			return val.activeInHierarchy;
		}
		return false;
	}

	private bool IsLoginRoomPanelActive()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)");
		if ((Object)(object)val != (Object)null)
		{
			return val.activeInHierarchy;
		}
		return false;
	}

	private bool ClickFirstFriendJoinButton()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return false;
		}
		Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Button[] array2 = array;
		foreach (Button val2 in array2)
		{
			if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).gameObject == (Object)null) && ((Component)val2).gameObject.activeInHierarchy && ((Selectable)val2).interactable)
			{
				string hierarchyPath = GetHierarchyPath(((Component)val2).transform);
				if (!string.IsNullOrEmpty(hierarchyPath) && hierarchyPath.Contains("/friend@go/friend@btn"))
				{
					((UnityEvent)val2.onClick).Invoke();
					return true;
				}
			}
		}
		return false;
	}

	private void StartLobbyAutoJoinFriend(string reason)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		lobbyJoinState = LobbyJoinState.OpenRoomPanel;
		lobbyJoinInProgress = true;
		lobbyJoinIsMyTown = false;
		lobbyJoinRefreshAttempts = 0;
		lobbyJoinNextActionAt = Time.unscaledTime;
		lobbyAutoJoinStatus = "Starting auto join...";
		lobbyNextAutoJoinAttemptAt = Time.unscaledTime + 2f;
		AddMenuNotification("Auto Join Friend: " + reason, new Color(0.55f, 0.88f, 1f));
	}

	private void StopLobbyAutoJoin(string status)
	{
		lobbyJoinInProgress = false;
		lobbyJoinIsMyTown = false;
		lobbyJoinState = LobbyJoinState.Idle;
		lobbyAutoJoinStatus = status;
		lobbyJoinNextActionAt = 0f;
		lobbyJoinRefreshAttempts = 0;
		lobbyNextAutoJoinAttemptAt = Time.unscaledTime + 2f;
	}

	private void StartLobbyAutoJoinMyTown(string reason)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		lobbyJoinState = LobbyJoinState.OpenRoomPanel;
		lobbyJoinInProgress = true;
		lobbyJoinIsMyTown = true;
		lobbyJoinRefreshAttempts = 0;
		lobbyJoinNextActionAt = Time.unscaledTime;
		lobbyAutoJoinStatus = "Starting auto join My Town...";
		lobbyNextAutoJoinAttemptAt = Time.unscaledTime + 2f;
		AddMenuNotification("Auto Join My Town: " + reason, new Color(0.55f, 0.88f, 1f));
	}

	private void RunLobbyAutoActions()
	{
		if (!IsLoginPanelActive())
		{
			if (lobbyJoinInProgress)
			{
				StopLobbyAutoJoin("Stopped (left lobby)");
			}
			return;
		}
		if (autoJoinFriendEnabled && !lobbyJoinInProgress && Time.unscaledTime >= lobbyNextAutoJoinAttemptAt)
		{
			StartLobbyAutoJoinFriend("Auto mode");
		}
		if (autoClickStartEnabled && !autoJoinFriendEnabled && !lobbyJoinInProgress && Time.unscaledTime >= lobbyNextAutoStartClickAt)
		{
			if (!IsLoginRoomPanelActive() && ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)/AniRoot@queueanimation/startGame@btn"))
			{
				lobbyAutoJoinStatus = "Clicked Start";
			}
			lobbyNextAutoStartClickAt = Time.unscaledTime + 2f;
		}
		if (!lobbyJoinInProgress || Time.unscaledTime < lobbyJoinNextActionAt)
		{
			return;
		}
		switch (lobbyJoinState)
		{
		case LobbyJoinState.OpenRoomPanel:
			if (IsLoginRoomPanelActive())
			{
				if (lobbyJoinIsMyTown)
				{
					lobbyJoinState = LobbyJoinState.SelectMyTownTab;
				}
				else
				{
					lobbyJoinState = LobbyJoinState.SelectFriendTab;
				}
				lobbyJoinNextActionAt = Time.unscaledTime + 0.3f;
				lobbyAutoJoinStatus = "Room panel opened";
			}
			else if (ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)/AniRoot@queueanimation/room@btn"))
			{
				lobbyAutoJoinStatus = "Opening room panel...";
				lobbyJoinNextActionAt = Time.unscaledTime + 0.6f;
			}
			else
			{
				StopLobbyAutoJoin("Room button not found");
			}
			break;
		case LobbyJoinState.SelectFriendTab:
			ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)/AniRoot/popup/content/background/tab_bg/tabBar@w/tab@list/Viewport/Content/friend@w/cell@btn");
			lobbyAutoJoinStatus = "Selecting Friend's Town tab...";
			lobbyJoinState = LobbyJoinState.ClickFriendJoin;
			lobbyJoinNextActionAt = Time.unscaledTime + 0.4f;
			break;
		case LobbyJoinState.ClickFriendJoin:
			if (ClickFirstFriendJoinButton())
			{
				StopLobbyAutoJoin("Joined friend town");
			}
			else if (lobbyJoinRefreshAttempts < 2)
			{
				lobbyJoinState = LobbyJoinState.RefreshAndRetry;
				lobbyJoinNextActionAt = Time.unscaledTime + 0.2f;
				lobbyAutoJoinStatus = "No friend slot, refreshing...";
			}
			else
			{
				StopLobbyAutoJoin("No friend town found");
			}
			break;
		case LobbyJoinState.SelectMyTownTab:
			ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)/AniRoot/popup/content/background/tab_bg/tabBar@w/tab@list/Viewport/Content/self@w/cell@btn");
			lobbyAutoJoinStatus = "Selecting My Town tab...";
			lobbyJoinState = LobbyJoinState.ClickMyTownJoin;
			lobbyJoinNextActionAt = Time.unscaledTime + 0.4f;
			break;
		case LobbyJoinState.ClickMyTownJoin:
			if (ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)/AniRoot/popup/content/background/town@unbreakscroll/Content/RoomCellWidget/selfRoom@go/selfRoomEnter@btn"))
			{
				StopLobbyAutoJoin("Joined My Town");
			}
			else
			{
				StopLobbyAutoJoin("My Town join button not found");
			}
			break;
		case LobbyJoinState.RefreshAndRetry:
			ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginRoomPanel(Clone)/AniRoot/popup/content/background/refresh@btn");
			lobbyJoinRefreshAttempts++;
			lobbyJoinState = LobbyJoinState.SelectFriendTab;
			lobbyJoinNextActionAt = Time.unscaledTime + 0.7f;
			lobbyAutoJoinStatus = $"Refresh {lobbyJoinRefreshAttempts}/2";
			break;
		}
	}

	private float GetCookTakeoutSafetyDelay()
	{
		return Mathf.Max(cookingTakeoutSafetyDelay, gameSpeed * 0.06f);
	}

	private float GetNearestPlayerDistance()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (Time.unscaledTime < nextNearestPlayerDistanceRefreshAt)
		{
			return cachedNearestPlayerDistance;
		}
		if ((Object)(object)cachedPlayerObject == (Object)null || !cachedPlayerObject.activeInHierarchy)
		{
			cachedPlayerObject = GameObject.Find("p_player_skeleton(Clone)");
			if ((Object)(object)cachedPlayerObject == (Object)null)
			{
				cachedNearestPlayerDistance = 999f;
				nextNearestPlayerDistanceRefreshAt = Time.unscaledTime + 1.5f;
				return cachedNearestPlayerDistance;
			}
		}
		Vector3 position = cachedPlayerObject.transform.position;
		float num = 999f;
		GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
		foreach (GameObject val in array)
		{
			if (!((Object)(object)val == (Object)null) && ((Object)val).name.Contains("p_player_skeleton") && (Object)(object)val != (Object)(object)cachedPlayerObject)
			{
				float num2 = Vector3.Distance(position, val.transform.position);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		cachedNearestPlayerDistance = num;
		nextNearestPlayerDistanceRefreshAt = Time.unscaledTime + 1.5f;
		return cachedNearestPlayerDistance;
	}

	private void RunBypassLogic(bool shouldHide)
	{
		bool targetState = !shouldHide;
		ManageObject(ref cacheStatusAnim, "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation", targetState);
		ManageObject(ref cacheCookUI, "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_cook_normal@list", targetState);
		ManageObject(ref cacheSkeletonBody, "p_player_skeleton(Clone)/sk_player_player_skeleton", targetState);
	}

	private void ManageObject(ref GameObject cached, string path, bool targetState)
	{
		if ((Object)(object)cached == (Object)null)
		{
			cached = GameObject.Find(path);
		}
		if ((Object)(object)cached != (Object)null && cached.activeSelf != targetState)
		{
			cached.SetActive(targetState);
		}
	}

	private void RunAutoFarmLogic()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		RefreshActivePriorityLocations();
		autoFarmTimer += Time.unscaledDeltaTime;
		priorityRecheckTimer += Time.unscaledDeltaTime;
		if (cameraStuckDisplayTimer > 0f)
		{
			cameraStuckDisplayTimer -= Time.unscaledDeltaTime;
		}
		switch (farmState)
		{
		case AutoFarmState.ScanningForNodes:
		{
			if (priorityRecheckTimer >= 60f)
			{
				priorityRecheckTimer = 0f;
				Vector3? activePriorityLocation = GetActivePriorityLocation();
				if (activePriorityLocation.HasValue)
				{
					float num = Vector3.Distance(((Component)Camera.main).transform.position, activePriorityLocation.Value);
					autoFarmStatus = $"Rechecking priority location ({num:F0}m)...";
					TeleportToLocation(activePriorityLocation.Value);
					currentPriorityLocation = activePriorityLocation;
					lastTeleportWasPriorityLocation = true;
					farmState = AutoFarmState.WaitingForPriorityArea;
					autoFarmTimer = 0f;
					break;
				}
			}
			Vector3? val = FindClosestPriorityNode(((Component)Camera.main).transform.position, Time.unscaledTime);
			if (val.HasValue)
			{
				float num2 = Vector3.Distance(((Component)Camera.main).transform.position, val.Value);
				autoFarmStatus = $"Teleporting to priority node ({num2:F0}m)...";
				TeleportToLocation(val.Value);
				lastNodePosition = val.Value;
				if (lastFoundPriorityNodeLocation.HasValue)
				{
					currentPriorityLocation = lastFoundPriorityNodeLocation;
				}
				lastTeleportWasPriorityLocation = currentPriorityLocation.HasValue;
				farmState = AutoFarmState.Collecting;
				autoFarmTimer = 0f;
				autoCollectClickedSinceArrival = false;
				cameraRotationAttempts = 0;
				break;
			}
			Vector3? val2 = (currentPriorityLocation.HasValue ? GetActivePriorityLocation() : ((Vector3?)null));
			if (val2.HasValue)
			{
				float num3 = Vector3.Distance(((Component)Camera.main).transform.position, val2.Value);
				autoFarmStatus = $"Going to priority location ({num3:F0}m)...";
				TeleportToLocation(val2.Value);
				currentPriorityLocation = val2;
				lastTeleportWasPriorityLocation = true;
				farmState = AutoFarmState.WaitingForPriorityArea;
				autoFarmTimer = 0f;
				break;
			}
			Vector3? val3 = FindClosestAvailableNode();
			if (val3.HasValue)
			{
				float num4 = Vector3.Distance(((Component)Camera.main).transform.position, val3.Value);
				autoFarmStatus = $"Teleporting to node ({num4:F0}m)...";
				TeleportToLocation(val3.Value);
				lastNodePosition = val3.Value;
				lastTeleportWasPriorityLocation = false;
				farmState = AutoFarmState.Collecting;
				autoFarmTimer = 0f;
				autoCollectClickedSinceArrival = false;
				cameraRotationAttempts = 0;
			}
			else
			{
				farmState = AutoFarmState.MovingToLocation;
				autoFarmTimer = 0f;
			}
			break;
		}
		case AutoFarmState.Collecting:
		{
			if (autoFarmTimer >= 5f)
			{
				recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
				FinishCollectingCycle();
				break;
			}
			if (autoFarmTimer >= 3f)
			{
				recentlyVisitedNodes[lastNodePosition] = Time.unscaledTime + 15f;
				FinishCollectingCycle();
				break;
			}
			bool flag14 = HasReadyAutoCollectPrompt() || HasAnyVisibleInteractPrompt();
			if (!autoCollectClickedSinceArrival && !auraFarmEnabled && !OverrideCameraPosition && !flag14)
			{
				if (autoFarmTimer >= 1f && cameraRotationAttempts == 0)
				{
					RotateCameraAroundPlayer(90f);
					cameraRotationAttempts = 1;
					autoFarmStatus = "Adjusting camera (90°)...";
					cameraStuckDisplayTimer = 2f;
				}
				else if (autoFarmTimer >= 1.75f && cameraRotationAttempts == 1)
				{
					RotateCameraAroundPlayer(90f);
					cameraRotationAttempts = 2;
					autoFarmStatus = "Adjusting camera (180°)...";
					cameraStuckDisplayTimer = 2f;
				}
				else if (autoFarmTimer >= 2.5f && cameraRotationAttempts == 2)
				{
					RotateCameraAroundPlayer(90f);
					cameraRotationAttempts = 3;
					autoFarmStatus = "Adjusting camera (270°)...";
					cameraStuckDisplayTimer = 2f;
				}
				else if (cameraRotationAttempts < 3)
				{
					autoFarmStatus = $"Collecting... ({3f - autoFarmTimer:F1}s remaining)";
				}
			}
			else
			{
				autoFarmStatus = $"Collecting... ({3f - autoFarmTimer:F1}s remaining)";
			}
			break;
		}
		case AutoFarmState.MovingToLocation:
		{
			if (farmLocations.Count == 0)
			{
				autoFarmStatus = "No locations configured!";
				break;
			}
			bool flag = IsAnyMushroomRadarEnabled();
			bool flag2 = showBlueberryRadar || showRaspberryRadar;
			bool flag3 = showTreeRadar;
			bool flag4 = showRareTreeRadar;
			bool flag5 = showAppleTreeRadar;
			bool flag6 = showOrangeTreeRadar;
			bool flag7 = showStoneRadar;
			bool flag8 = showOreRadar;
			bool flag9 = showFiddleheadRadar;
			bool flag10 = showTallMustardRadar;
			bool flag11 = showBurdockRadar;
			bool flag12 = showMustardGreensRadar;
			_ = currentLocationIndex;
			FarmLocation farmLocation = null;
			int num5 = 0;
			do
			{
				currentLocationIndex = (currentLocationIndex + 1) % farmLocations.Count;
				FarmLocation farmLocation2 = farmLocations[currentLocationIndex];
				bool flag13 = false;
				if (farmLocation2.Type == "any")
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "both" && (flag || flag2))
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "mushroom" && flag && IsMushroomLocationEnabled(farmLocation2.Name))
				{
					flag13 = true;
				}
				else if ((farmLocation2.Type == "berry" || farmLocation2.Type == "blueberry" || farmLocation2.Type == "redberry") && flag2)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "tree" && flag3)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "raretree" && flag4)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "appletree" && flag5)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "mandarintree" && flag6)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "stone" && flag7)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "ore" && flag8)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "event_fiddlehead" && flag9)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "event_tall_mustard" && flag10)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "event_burdock" && flag11)
				{
					flag13 = true;
				}
				else if (farmLocation2.Type == "event_mustard_greens" && flag12)
				{
					flag13 = true;
				}
				if (!flag13)
				{
					num5++;
					continue;
				}
				farmLocation = farmLocation2;
				break;
			}
			while (num5 < farmLocations.Count);
			if (farmLocation == null)
			{
				autoFarmStatus = "No matching locations for enabled toggles!";
				break;
			}
			autoFarmStatus = "Moving to " + farmLocation.Name + "...";
			TeleportToLocation(farmLocation.Position);
			farmState = AutoFarmState.LoadingArea;
			autoFarmTimer = 0f;
			break;
		}
		case AutoFarmState.LoadingArea:
			if (autoFarmTimer >= areaLoadDelay)
			{
				farmState = AutoFarmState.WaitingForNodes;
				autoFarmTimer = 0f;
			}
			else
			{
				autoFarmStatus = $"Loading area... ({areaLoadDelay - autoFarmTimer:F1}s remaining)";
			}
			break;
		case AutoFarmState.WaitingForNodes:
		{
			Vector3? val4 = FindClosestAvailableNode();
			if (val4.HasValue)
			{
				float num6 = Vector3.Distance(((Component)Camera.main).transform.position, val4.Value);
				autoFarmStatus = $"Node found! Teleporting ({num6:F0}m)...";
				TeleportToLocation(val4.Value);
				lastNodePosition = val4.Value;
				farmState = AutoFarmState.Collecting;
				autoFarmTimer = 0f;
				autoCollectClickedSinceArrival = false;
				cameraRotationAttempts = 0;
			}
			else if (autoFarmTimer >= 5f)
			{
				autoFarmStatus = "No nodes found, cycling...";
				farmState = AutoFarmState.MovingToLocation;
				autoFarmTimer = 0f;
			}
			else
			{
				autoFarmStatus = $"Scanning for nodes... ({5f - autoFarmTimer:F1}s)";
			}
			break;
		}
		case AutoFarmState.WaitingForPriorityArea:
			if (autoFarmTimer >= areaLoadDelay)
			{
				farmState = AutoFarmState.Collecting;
				autoFarmTimer = 0f;
				autoCollectClickedSinceArrival = false;
				cameraRotationAttempts = 0;
				autoFarmStatus = "Farming at priority location...";
			}
			else
			{
				autoFarmStatus = $"Loading priority area... ({areaLoadDelay - autoFarmTimer:F1}s remaining)";
			}
			break;
		case AutoFarmState.TeleportingToNode:
			break;
		}
	}

	private Vector3? FindClosestAvailableNode()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		if (!isRadarActive || (Object)(object)radarContainer == (Object)null)
		{
			return null;
		}
		Vector3 position = ((Component)Camera.main).transform.position;
		Vector3? result = null;
		float num = float.MaxValue;
		float unscaledTime = Time.unscaledTime;
		List<Vector3> list = new List<Vector3>();
		foreach (KeyValuePair<Vector3, float> recentlyVisitedNode in recentlyVisitedNodes)
		{
			if (unscaledTime >= recentlyVisitedNode.Value)
			{
				list.Add(recentlyVisitedNode.Key);
			}
		}
		foreach (Vector3 item in list)
		{
			recentlyVisitedNodes.Remove(item);
		}
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			TextMesh componentInChildren = ((Component)child).gameObject.GetComponentInChildren<TextMesh>();
			if ((Object)(object)componentInChildren == (Object)null)
			{
				continue;
			}
			string text = componentInChildren.text;
			if (text.Contains("[CD]"))
			{
				continue;
			}
			bool flag = false;
			foreach (Vector3 key in recentlyVisitedNodes.Keys)
			{
				if (Vector3.Distance(child.position, key) < 2f)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			bool flag2 = false;
			if (ShouldShowMushroomByLabel(text) || (showFiddleheadRadar && text.Contains("Fiddlehead")) || (showTallMustardRadar && text.Contains("Tall Mustard")) || (showBurdockRadar && text.Contains("Burdock")) || (showMustardGreensRadar && text.Contains("Mustard Greens")))
			{
				flag2 = true;
			}
			else if (text.Contains("Blueberry") && showBlueberryRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Raspberry") && showRaspberryRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Rare Tree") && showRareTreeRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Apple Tree") && showAppleTreeRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Mandarin Tree") && showOrangeTreeRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Stone") && showStoneRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Ore") && showOreRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Tree") && showTreeRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Bubble") && showBubbleRadar)
			{
				flag2 = true;
			}
			else if (text.Contains("Insect") && showInsectRadar)
			{
				flag2 = true;
			}
			if (flag2)
			{
				float num2 = Vector3.Distance(position, child.position);
				if (num2 < num)
				{
					num = num2;
					result = child.position;
				}
			}
		}
		return result;
	}

	private Vector3? FindClosestPriorityNode(Vector3 playerPos, float currentTime)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		lastFoundPriorityNodeLocation = null;
		if (!priorityOysterMushroom && !priorityButtonMushroom && !priorityPennyBun && !priorityShiitake && !priorityTruffle && !priorityFiddlehead && !priorityTallMustard && !priorityBurdock && !priorityMustardGreens && !priorityBlueberry && !priorityRaspberry && !priorityBubble && !priorityInsect)
		{
			return null;
		}
		Vector3? result = null;
		float num = float.MaxValue;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			TextMesh componentInChildren = ((Component)child).gameObject.GetComponentInChildren<TextMesh>();
			if ((Object)(object)componentInChildren == (Object)null)
			{
				continue;
			}
			string text = componentInChildren.text;
			if (text.Contains("[CD]"))
			{
				continue;
			}
			bool flag = false;
			foreach (Vector3 key in recentlyVisitedNodes.Keys)
			{
				if (Vector3.Distance(child.position, key) < 2f)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			bool flag2 = false;
			if (priorityOysterMushroom && text.Contains("Oyster"))
			{
				flag2 = true;
			}
			else if (priorityButtonMushroom && text.Contains("Button"))
			{
				flag2 = true;
			}
			else if (priorityPennyBun && text.Contains("Penny Bun"))
			{
				flag2 = true;
			}
			else if (priorityShiitake && text.Contains("Shiitake"))
			{
				flag2 = true;
			}
			else if (priorityTruffle && text.Contains("Truffle"))
			{
				flag2 = true;
			}
			else if (priorityFiddlehead && text.Contains("Fiddlehead"))
			{
				flag2 = true;
			}
			else if (priorityTallMustard && (text.Contains("Tall Mustard") || text.Contains("Mustard")))
			{
				flag2 = true;
			}
			else if (priorityBurdock && text.Contains("Burdock"))
			{
				flag2 = true;
			}
			else if (priorityMustardGreens && text.Contains("Mustard Greens"))
			{
				flag2 = true;
			}
			else if (priorityBlueberry && text.Contains("Blueberry") && showBlueberryRadar)
			{
				flag2 = true;
			}
			else if (priorityRaspberry && text.Contains("Raspberry") && showRaspberryRadar)
			{
				flag2 = true;
			}
			else if (priorityBubble && text.Contains("Bubble") && showBubbleRadar)
			{
				flag2 = true;
			}
			else if (priorityInsect && text.Contains("Insect") && showInsectRadar)
			{
				flag2 = true;
			}
			if (!flag2)
			{
				continue;
			}
			Vector3? priorityLocationForNodeText = GetPriorityLocationForNodeText(text);
			if (!priorityLocationForNodeText.HasValue || IsPriorityLocationAvailable(priorityLocationForNodeText.Value, currentTime))
			{
				float num2 = Vector3.Distance(playerPos, child.position);
				if (num2 < num)
				{
					num = num2;
					result = child.position;
					lastFoundPriorityNodeLocation = priorityLocationForNodeText;
				}
			}
		}
		return result;
	}

	private bool IsPriorityLocationAvailable(Vector3 loc, float currentTime)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		for (int i = 0; i < activePriorityLocations.Count; i++)
		{
			if (activePriorityLocations[i] == loc)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (priorityLocationCooldowns.ContainsKey(loc))
		{
			return currentTime - priorityLocationCooldowns[loc] > 300f;
		}
		return true;
	}

	private Vector3? GetPriorityLocationForNodeText(string text)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		if (text.Contains("Oyster"))
		{
			return priorityLocations["Oyster Mushroom"];
		}
		if (text.Contains("Button"))
		{
			return priorityLocations["Button Mushroom"];
		}
		if (text.Contains("Penny Bun"))
		{
			return priorityLocations["Penny Bun"];
		}
		if (text.Contains("Shiitake"))
		{
			return priorityLocations["Shiitake"];
		}
		if (text.Contains("Truffle"))
		{
			return priorityLocations["Black Truffle"];
		}
		if (text.Contains("Fiddlehead"))
		{
			return priorityLocations["Fiddlehead"];
		}
		if (text.Contains("Tall Mustard"))
		{
			return priorityLocations["Tall Mustard"];
		}
		if (text.Contains("Burdock"))
		{
			return priorityLocations["Burdock"];
		}
		if (text.Contains("Mustard Greens"))
		{
			return priorityLocations["Mustard Greens"];
		}
		if (text.Contains("Blueberry"))
		{
			return priorityLocations["Blueberry"];
		}
		if (text.Contains("Raspberry"))
		{
			return priorityLocations["Raspberry"];
		}
		return null;
	}

	private Vector3? GetActivePriorityLocation()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		RefreshActivePriorityLocations();
		if (currentPriorityLocation.HasValue)
		{
			Vector3 value = currentPriorityLocation.Value;
			bool flag = false;
			for (int i = 0; i < activePriorityLocations.Count; i++)
			{
				if (activePriorityLocations[i] == value)
				{
					flag = true;
					break;
				}
			}
			if (flag && (!priorityLocationCooldowns.ContainsKey(value) || Time.unscaledTime - priorityLocationCooldowns[value] > 300f))
			{
				return value;
			}
		}
		foreach (Vector3 activePriorityLocation in activePriorityLocations)
		{
			if (!priorityLocationCooldowns.ContainsKey(activePriorityLocation) || Time.unscaledTime - priorityLocationCooldowns[activePriorityLocation] > 300f)
			{
				return activePriorityLocation;
			}
		}
		return null;
	}

	private void FinishCollectingCycle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (autoCollectClickedSinceArrival || auraFarmEnabled)
		{
			TryStampVisitedResourceNodeCooldown(lastNodePosition);
		}
		if (lastTeleportWasPriorityLocation && currentPriorityLocation.HasValue)
		{
			if (autoCollectClickedSinceArrival)
			{
				priorityLocationCooldowns.Remove(currentPriorityLocation.Value);
			}
			else
			{
				priorityLocationCooldowns[currentPriorityLocation.Value] = Time.unscaledTime;
				currentPriorityLocation = null;
			}
		}
		lastTeleportWasPriorityLocation = false;
		farmState = AutoFarmState.ScanningForNodes;
		autoFarmTimer = 0f;
	}

	private void TryStampVisitedResourceNodeCooldown(Vector3 nodePosition)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		float bestSqr = 9f;
		int bestIndex = -1;
		float bestDuration = 0f;
		string bestLabel = string.Empty;
		Dictionary<int, float> bestCooldowns = null;
		Dictionary<int, float> bestHideUntil = null;
		TrySelectVisitedResourceCooldown(nodePosition, TreePositions, treeCooldowns_res, treeHideUntil_res, treeCooldownDuration_res, "Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		TrySelectVisitedResourceCooldown(nodePosition, RareTreePositions, rareTreeCooldowns_res, rareTreeHideUntil_res, rareTreeCooldownDuration_res, "Rare Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		TrySelectVisitedResourceCooldown(nodePosition, AppleTreePositions, appleTreeCooldowns_res, appleTreeHideUntil_res, appleTreeCooldownDuration_res, "Apple Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		TrySelectVisitedResourceCooldown(nodePosition, OrangeTreePositions, orangeTreeCooldowns_res, orangeTreeHideUntil_res, orangeTreeCooldownDuration_res, "Mandarin Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		TrySelectVisitedResourceCooldown(nodePosition, RockPositions, rockCooldowns, rockHideUntil, rockCooldownDuration, "Stone", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		TrySelectVisitedResourceCooldown(nodePosition, OrePositions, oreCooldowns, oreHideUntil, oreCooldownDuration, "Ore", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		if (bestCooldowns != null && bestHideUntil != null && bestIndex >= 0)
		{
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime + Math.Max(1f, bestDuration);
			float value = unscaledTime + 10f;
			if (!bestCooldowns.TryGetValue(bestIndex, out var value2) || value2 < num)
			{
				bestCooldowns[bestIndex] = num;
			}
			bestHideUntil[bestIndex] = value;
			MelonLogger.Msg($"[AutoFarm] Visit fallback cooldown stamped: {bestLabel} #{bestIndex} ({Math.Max(1f, bestDuration):F1}s)");
		}
	}

	private void TrySelectVisitedResourceCooldown(Vector3 nodePosition, Vector3[] candidates, Dictionary<int, float> cooldowns, Dictionary<int, float> hideUntil, float duration, string label, ref float bestSqr, ref int bestIndex, ref float bestDuration, ref string bestLabel, ref Dictionary<int, float> bestCooldowns, ref Dictionary<int, float> bestHideUntil)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int num = FindClosestItemIndexLocal(nodePosition, candidates);
		if (num >= 0)
		{
			Vector3 val = candidates[num] - nodePosition;
			float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
			if (!(sqrMagnitude >= bestSqr))
			{
				bestSqr = sqrMagnitude;
				bestIndex = num;
				bestDuration = duration;
				bestLabel = label;
				bestCooldowns = cooldowns;
				bestHideUntil = hideUntil;
			}
		}
	}

	private bool IsCurrentPriorityNodeNearby(float maxDistance)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (!currentPriorityLocation.HasValue || (Object)(object)radarContainer == (Object)null || (Object)(object)Camera.main == (Object)null)
		{
			return false;
		}
		string priorityTokenForLocation = GetPriorityTokenForLocation(currentPriorityLocation.Value);
		if (string.IsNullOrEmpty(priorityTokenForLocation))
		{
			return false;
		}
		Vector3 position = ((Component)Camera.main).transform.position;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			TextMesh componentInChildren = ((Component)child).gameObject.GetComponentInChildren<TextMesh>();
			if (!((Object)(object)componentInChildren == (Object)null) && !string.IsNullOrEmpty(componentInChildren.text))
			{
				string text = componentInChildren.text;
				if (!text.Contains("[CD]") && text.Contains(priorityTokenForLocation) && Vector3.Distance(position, child.position) <= maxDistance)
				{
					return true;
				}
			}
		}
		return false;
	}

	private string GetPriorityTokenForLocation(Vector3 loc)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (loc == priorityLocations["Oyster Mushroom"])
		{
			return "Oyster";
		}
		if (loc == priorityLocations["Button Mushroom"])
		{
			return "Button";
		}
		if (loc == priorityLocations["Penny Bun"])
		{
			return "Penny Bun";
		}
		if (loc == priorityLocations["Shiitake"])
		{
			return "Shiitake";
		}
		if (loc == priorityLocations["Black Truffle"])
		{
			return "Truffle";
		}
		if (loc == priorityLocations["Fiddlehead"])
		{
			return "Fiddlehead";
		}
		if (loc == priorityLocations["Tall Mustard"])
		{
			return "Tall Mustard";
		}
		if (loc == priorityLocations["Burdock"])
		{
			return "Burdock";
		}
		if (loc == priorityLocations["Mustard Greens"])
		{
			return "Mustard Greens";
		}
		if (loc == priorityLocations["Blueberry"])
		{
			return "Blueberry";
		}
		if (loc == priorityLocations["Raspberry"])
		{
			return "Raspberry";
		}
		return string.Empty;
	}

	private void RefreshActivePriorityLocations()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> list = new List<Vector3>();
		if (priorityOysterMushroom)
		{
			list.Add(priorityLocations["Oyster Mushroom"]);
		}
		if (priorityButtonMushroom)
		{
			list.Add(priorityLocations["Button Mushroom"]);
		}
		if (priorityPennyBun)
		{
			list.Add(priorityLocations["Penny Bun"]);
		}
		if (priorityShiitake)
		{
			list.Add(priorityLocations["Shiitake"]);
		}
		if (priorityTruffle)
		{
			list.Add(priorityLocations["Black Truffle"]);
		}
		if (priorityFiddlehead)
		{
			list.Add(priorityLocations["Fiddlehead"]);
		}
		if (priorityTallMustard)
		{
			list.Add(priorityLocations["Tall Mustard"]);
		}
		if (priorityBurdock)
		{
			list.Add(priorityLocations["Burdock"]);
		}
		if (priorityMustardGreens)
		{
			list.Add(priorityLocations["Mustard Greens"]);
		}
		if (priorityBlueberry)
		{
			list.Add(priorityLocations["Blueberry"]);
		}
		if (priorityRaspberry)
		{
			list.Add(priorityLocations["Raspberry"]);
		}
		activePriorityLocations = list;
		List<Vector3> list2 = new List<Vector3>();
		foreach (Vector3 key in priorityLocationCooldowns.Keys)
		{
			bool flag = false;
			for (int i = 0; i < activePriorityLocations.Count; i++)
			{
				if (activePriorityLocations[i] == key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(key);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			priorityLocationCooldowns.Remove(list2[j]);
		}
	}

	private void ToggleRadar()
	{
		isRadarActive = !isRadarActive;
		if (!isRadarActive)
		{
			Cleanup();
		}
		else
		{
			lastScanTime = Time.unscaledTime;
			RunRadar();
		}
		MelonLogger.Msg(isRadarActive ? "Radar Active" : "Radar Cleaned Up");
	}

	private bool AnyRadarLootToggleEnabled()
	{
		if (!IsAnyMushroomRadarEnabled() && !showFiddleheadRadar && !showTallMustardRadar && !showBurdockRadar && !showMustardGreensRadar && !showBlueberryRadar && !showRaspberryRadar && !showStoneRadar && !showOreRadar && !showTreeRadar && !showRareTreeRadar && !showAppleTreeRadar && !showOrangeTreeRadar && !showBubbleRadar && !showInsectRadar && !showFishShadowRadar)
		{
			return showMeteorRadar;
		}
		return true;
	}

	private bool IsAnyMushroomRadarEnabled()
	{
		if (!showMushroomRadar && !showOysterMushroomRadar && !showButtonMushroomRadar && !showPennyBunRadar && !showShiitakeRadar)
		{
			return showTruffleRadar;
		}
		return true;
	}

	private bool AreAllMushroomRadarsEnabled()
	{
		if (showOysterMushroomRadar && showButtonMushroomRadar && showPennyBunRadar && showShiitakeRadar)
		{
			return showTruffleRadar;
		}
		return false;
	}

	private bool ShouldShowMushroomByLabel(string labelText)
	{
		if (string.IsNullOrEmpty(labelText))
		{
			return false;
		}
		if (showMushroomRadar)
		{
			if (!labelText.Contains("Mushroom") && !labelText.Contains("Oyster") && !labelText.Contains("Button") && !labelText.Contains("Penny Bun") && !labelText.Contains("Shiitake"))
			{
				return labelText.Contains("Truffle");
			}
			return true;
		}
		if ((!showOysterMushroomRadar || !labelText.Contains("Oyster")) && (!showButtonMushroomRadar || !labelText.Contains("Button")) && (!showPennyBunRadar || !labelText.Contains("Penny Bun")) && (!showShiitakeRadar || !labelText.Contains("Shiitake")))
		{
			if (showTruffleRadar)
			{
				return labelText.Contains("Truffle");
			}
			return false;
		}
		return true;
	}

	private bool IsMushroomLocationEnabled(string locationName)
	{
		if (showMushroomRadar)
		{
			return true;
		}
		string text = (locationName ?? string.Empty).ToLowerInvariant();
		if (text.Contains("oyster"))
		{
			return showOysterMushroomRadar;
		}
		if (text.Contains("button"))
		{
			return showButtonMushroomRadar;
		}
		if (text.Contains("penny"))
		{
			return showPennyBunRadar;
		}
		if (text.Contains("shiitake"))
		{
			return showShiitakeRadar;
		}
		if (text.Contains("truffle"))
		{
			return showTruffleRadar;
		}
		if (!showOysterMushroomRadar && !showButtonMushroomRadar && !showPennyBunRadar && !showShiitakeRadar)
		{
			return showTruffleRadar;
		}
		return true;
	}

	private bool ShouldShowForageMesh(string forageText)
	{
		if (forageText.Contains("pleurotus"))
		{
			if (!showMushroomRadar)
			{
				return showOysterMushroomRadar;
			}
			return true;
		}
		if (forageText.Contains("tricholoma"))
		{
			if (!showMushroomRadar)
			{
				return showButtonMushroomRadar;
			}
			return true;
		}
		if (forageText.Contains("boletus"))
		{
			if (!showMushroomRadar)
			{
				return showPennyBunRadar;
			}
			return true;
		}
		if (forageText.Contains("shiitake"))
		{
			if (!showMushroomRadar)
			{
				return showShiitakeRadar;
			}
			return true;
		}
		if (forageText.Contains("truffle"))
		{
			if (!showMushroomRadar)
			{
				return showTruffleRadar;
			}
			return true;
		}
		if (forageText.Contains("fiddlehead") || forageText.Contains("fiddle") || forageText.Contains("fern") || forageText.Contains("pterid") || forageText.Contains("bracken"))
		{
			return showFiddleheadRadar;
		}
		if (forageText.Contains("burdock"))
		{
			return showBurdockRadar;
		}
		if (forageText.Contains("shepherdspurse") || (forageText.Contains("mustard") && forageText.Contains("green")) || forageText.Contains("mustard greens") || forageText.Contains("mustardgreens") || forageText.Contains("mustard_green") || forageText.Contains("mustardgreen") || forageText.Contains("greens"))
		{
			return showMustardGreensRadar;
		}
		if (forageText.Contains("tall mustard") || forageText.Contains("tallmustard") || forageText.Contains("mustard"))
		{
			return showTallMustardRadar;
		}
		return showMushroomRadar;
	}

	private void CheckRadarAutoToggle()
	{
		bool flag = AnyRadarLootToggleEnabled();
		if (!flag && isRadarActive)
		{
			isRadarActive = false;
			Cleanup();
			MelonLogger.Msg("Radar Auto-Disabled");
		}
		if (!autoFarmActive)
		{
			if (flag)
			{
				autoFarmStatus = "READY";
			}
			else
			{
				autoFarmStatus = "NO_TOGGLES";
			}
		}
	}

	private void ToggleAutoFarm()
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		bool flag = AnyRadarLootToggleEnabled();
		if (!autoFarmActive)
		{
			if (!flag)
			{
				autoFarmStatus = "NO_TOGGLES_ERROR";
				return;
			}
			if (!isRadarActive)
			{
				autoFarmStatus = "RADAR_OFF_ERROR";
				return;
			}
		}
		autoFarmActive = !autoFarmActive;
		if (autoFarmActive)
		{
			gameSpeed = 5f;
			CheckRadarAutoToggle();
			farmState = AutoFarmState.ScanningForNodes;
			autoFarmStatus = "Starting Auto Farm...";
			autoFarmTimer = 0f;
			currentLocationIndex = 0;
			recentlyVisitedNodes.Clear();
			cameraRotationAttempts = 0;
			priorityLocationCooldowns.Clear();
			RefreshActivePriorityLocations();
			currentPriorityLocation = GetActivePriorityLocation();
			lastTeleportWasPriorityLocation = false;
			priorityRecheckTimer = 0f;
			int num = GetAutoFarmAutoStopSeconds();
			if (autoFarmAutoStopEnabled && num > 0)
			{
				autoFarmAutoStopAt = Time.unscaledTime + (float)num;
				AddMenuNotification("Auto Farm auto-stop set: " + FormatDurationHms(num), new Color(0.55f, 0.88f, 1f));
			}
			else
			{
				autoFarmAutoStopAt = -1f;
			}
			MelonLogger.Msg("[AUTO FARM] Enabled");
		}
		else
		{
			farmState = AutoFarmState.Idle;
			autoFarmStatus = "READY";
			autoFarmTimer = 0f;
			gameSpeed = 1f;
			OverrideCameraPosition = false;
			cameraOverrideFramesRemaining = 0;
			currentPriorityLocation = null;
			lastTeleportWasPriorityLocation = false;
			autoFarmAutoStopAt = -1f;
			MelonLogger.Msg("[AUTO FARM] Disabled");
		}
	}

	private int GetAutoFarmAutoStopSeconds()
	{
		return Math.Max(0, autoFarmAutoStopHours) * 3600 + Math.Max(0, autoFarmAutoStopMinutes) * 60 + Math.Max(0, autoFarmAutoStopSeconds);
	}

	private int GetAutoCookAutoStopSeconds()
	{
		return Math.Max(0, autoCookAutoStopHours) * 3600 + Math.Max(0, autoCookAutoStopMinutes) * 60 + Math.Max(0, autoCookAutoStopSeconds);
	}

	private int GetAutoResourceFarmAutoStopSeconds()
	{
		return Math.Max(0, autoResourceFarmAutoStopHours) * 3600 + Math.Max(0, autoResourceFarmAutoStopMinutes) * 60 + Math.Max(0, autoResourceFarmAutoStopSeconds);
	}

	private int GetAutoFishFarmAutoStopSeconds()
	{
		return Math.Max(0, autoFishFarmAutoStopHours) * 3600 + Math.Max(0, autoFishFarmAutoStopMinutes) * 60 + Math.Max(0, autoFishFarmAutoStopSeconds);
	}

	public string FormatDurationHms(int totalSeconds)
	{
		totalSeconds = Math.Max(0, totalSeconds);
		int num = totalSeconds / 3600;
		int num2 = totalSeconds % 3600 / 60;
		int num3 = totalSeconds % 60;
		return num.ToString("00") + ":" + num2.ToString("00") + ":" + num3.ToString("00");
	}

	public void RunRadar()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)radarContainer == (Object)null)
		{
			radarContainer = new GameObject("Universal_Mushroom_Radar");
			Object.DontDestroyOnLoad((Object)(object)radarContainer);
		}
		else
		{
			radarCleanupMarkers.Clear();
			foreach (KeyValuePair<GameObject, GameObject> item2 in markerToTarget)
			{
				if ((Object)(object)item2.Key == (Object)null || (Object)(object)item2.Value == (Object)null)
				{
					radarCleanupMarkers.Add(item2.Key);
				}
			}
			foreach (GameObject radarCleanupMarker in radarCleanupMarkers)
			{
				markerToTarget.Remove(radarCleanupMarker);
			}
			radarCleanupTrackedIds.Clear();
			foreach (KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
			{
				if ((Object)(object)trackedObjectMarker.Value == (Object)null)
				{
					radarCleanupTrackedIds.Add(trackedObjectMarker.Key);
				}
			}
			foreach (int radarCleanupTrackedId in radarCleanupTrackedIds)
			{
				trackedObjectMarkers.Remove(radarCleanupTrackedId);
			}
			radarDestroyBuffer.Clear();
			for (int num = radarContainer.transform.childCount - 1; num >= 0; num--)
			{
				Transform child = radarContainer.transform.GetChild(num);
				if (!((Object)(object)child == (Object)null))
				{
					GameObject gameObject = ((Component)child).gameObject;
					if (!((Object)gameObject).name.StartsWith("TrackedMarker_"))
					{
						radarDestroyBuffer.Add(gameObject);
					}
				}
			}
			foreach (GameObject item3 in radarDestroyBuffer)
			{
				Object.Destroy((Object)(object)item3);
			}
		}
		Camera main = Camera.main;
		if ((Object)(object)main == (Object)null)
		{
			return;
		}
		BindingFlags val = (BindingFlags)62;
		Type type = Type.GetType("ScriptsRefactory.BaseService.RenderSystem.Brg.BrgManager, Client");
		Object val2;
		if (type == (Type)null)
		{
			val2 = null;
		}
		else
		{
			FieldInfo field = type.GetField("_manager", val);
			val2 = ((field != (FieldInfo)null) ? field.GetValue((Object)null) : null);
		}
		Object val3 = val2;
		EnsureRadarMaterials();
		Material val4 = radarLineMaterial;
		Material val5 = radarFillMaterial;
		if ((Object)(object)val4 == (Object)null || (Object)(object)val5 == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)main).transform.position;
		if (showBlueberryRadar)
		{
			float unscaledTime = Time.unscaledTime;
			for (int i = 0; i < blueberryPositions.Length; i++)
			{
				Vector3 val6 = blueberryPositions[i];
				if (!(Vector3.Distance(position, val6) <= 80f))
				{
					continue;
				}
				if (blueberryHideUntil.ContainsKey(i) && unscaledTime < blueberryHideUntil[i])
				{
					float num2 = blueberryHideUntil[i] - 10f - 4f + 4f;
					if (unscaledTime >= num2)
					{
						continue;
					}
				}
				bool flag = blueberryCooldowns.ContainsKey(i) && unscaledTime < blueberryCooldowns[i];
				if (flag && (!blueberryHideUntil.ContainsKey(i) || unscaledTime >= blueberryHideUntil[i]))
				{
					CreateMarker(val6, "blueberry_cooldown", val4, val5);
				}
				else if (!flag)
				{
					CreateMarker(val6, "blueberry", val4, val5);
				}
			}
		}
		if (showStoneRadar)
		{
			float unscaledTime2 = Time.unscaledTime;
			for (int j = 0; j < RockPositions.Length; j++)
			{
				Vector3 val7 = RockPositions[j];
				if (Vector3.Distance(position, val7) <= 80f)
				{
					bool flag2 = rockCooldowns.ContainsKey(j) && unscaledTime2 < rockCooldowns[j];
					bool flag3 = rockHideUntil.ContainsKey(j) && unscaledTime2 < rockHideUntil[j];
					if (flag2 && (!rockHideUntil.ContainsKey(j) || unscaledTime2 >= rockHideUntil[j]))
					{
						CreateMarker(val7, "stone_cooldown", val4, val5);
					}
					else if (!flag2 && !flag3)
					{
						CreateMarker(val7, "stone", val4, val5);
					}
				}
			}
		}
		if (showTreeRadar)
		{
			float unscaledTime3 = Time.unscaledTime;
			for (int k = 0; k < TreePositions.Length; k++)
			{
				Vector3 val8 = TreePositions[k];
				if (Vector3.Distance(position, val8) <= 80f)
				{
					bool flag4 = treeCooldowns_res.ContainsKey(k) && unscaledTime3 < treeCooldowns_res[k];
					bool flag5 = treeHideUntil_res.ContainsKey(k) && unscaledTime3 < treeHideUntil_res[k];
					if (flag4 && (!treeHideUntil_res.ContainsKey(k) || unscaledTime3 >= treeHideUntil_res[k]))
					{
						CreateMarker(val8, "tree_cooldown", val4, val5);
					}
					else if (!flag4 && !flag5)
					{
						CreateMarker(val8, "tree", val4, val5);
					}
				}
			}
		}
		if (showRareTreeRadar)
		{
			float unscaledTime4 = Time.unscaledTime;
			for (int l = 0; l < RareTreePositions.Length; l++)
			{
				Vector3 val9 = RareTreePositions[l];
				if (Vector3.Distance(position, val9) <= 80f)
				{
					bool flag6 = rareTreeCooldowns_res.ContainsKey(l) && unscaledTime4 < rareTreeCooldowns_res[l];
					bool flag7 = rareTreeHideUntil_res.ContainsKey(l) && unscaledTime4 < rareTreeHideUntil_res[l];
					if (flag6 && (!rareTreeHideUntil_res.ContainsKey(l) || unscaledTime4 >= rareTreeHideUntil_res[l]))
					{
						CreateMarker(val9, "rare_tree_cooldown", val4, val5);
					}
					else if (!flag6 && !flag7)
					{
						CreateMarker(val9, "rare_tree", val4, val5);
					}
				}
			}
		}
		if (showAppleTreeRadar)
		{
			float unscaledTime5 = Time.unscaledTime;
			for (int m = 0; m < AppleTreePositions.Length; m++)
			{
				Vector3 val10 = AppleTreePositions[m];
				if (Vector3.Distance(position, val10) <= 80f)
				{
					bool flag8 = appleTreeCooldowns_res.ContainsKey(m) && unscaledTime5 < appleTreeCooldowns_res[m];
					bool flag9 = appleTreeHideUntil_res.ContainsKey(m) && unscaledTime5 < appleTreeHideUntil_res[m];
					if (flag8 && (!appleTreeHideUntil_res.ContainsKey(m) || unscaledTime5 >= appleTreeHideUntil_res[m]))
					{
						CreateMarker(val10, "apple_tree_cooldown", val4, val5);
					}
					else if (!flag8 && !flag9)
					{
						CreateMarker(val10, "apple_tree", val4, val5);
					}
				}
			}
		}
		if (showOrangeTreeRadar)
		{
			float unscaledTime6 = Time.unscaledTime;
			for (int n = 0; n < OrangeTreePositions.Length; n++)
			{
				Vector3 val11 = OrangeTreePositions[n];
				if (Vector3.Distance(position, val11) <= 80f)
				{
					bool flag10 = orangeTreeCooldowns_res.ContainsKey(n) && unscaledTime6 < orangeTreeCooldowns_res[n];
					bool flag11 = orangeTreeHideUntil_res.ContainsKey(n) && unscaledTime6 < orangeTreeHideUntil_res[n];
					if (flag10 && (!orangeTreeHideUntil_res.ContainsKey(n) || unscaledTime6 >= orangeTreeHideUntil_res[n]))
					{
						CreateMarker(val11, "orange_tree_cooldown", val4, val5);
					}
					else if (!flag10 && !flag11)
					{
						CreateMarker(val11, "orange_tree", val4, val5);
					}
				}
			}
		}
		if (showOreRadar)
		{
			float unscaledTime7 = Time.unscaledTime;
			for (int num3 = 0; num3 < OrePositions.Length; num3++)
			{
				Vector3 val12 = OrePositions[num3];
				if (Vector3.Distance(position, val12) <= 80f)
				{
					bool flag12 = oreCooldowns.ContainsKey(num3) && unscaledTime7 < oreCooldowns[num3];
					bool flag13 = oreHideUntil.ContainsKey(num3) && unscaledTime7 < oreHideUntil[num3];
					if (flag12 && (!oreHideUntil.ContainsKey(num3) || unscaledTime7 >= oreHideUntil[num3]))
					{
						CreateMarker(val12, "ore_cooldown", val4, val5);
					}
					else if (!flag12 && !flag13)
					{
						CreateMarker(val12, "ore", val4, val5);
					}
				}
			}
		}
		if (showRaspberryRadar)
		{
			float unscaledTime8 = Time.unscaledTime;
			for (int num4 = 0; num4 < raspberryPositions.Length; num4++)
			{
				Vector3 val13 = raspberryPositions[num4];
				if (!(Vector3.Distance(position, val13) <= 80f))
				{
					continue;
				}
				if (raspberryHideUntil.ContainsKey(num4) && unscaledTime8 < raspberryHideUntil[num4])
				{
					float num5 = raspberryHideUntil[num4] - 10f - 4f + 4f;
					if (unscaledTime8 >= num5)
					{
						continue;
					}
				}
				bool flag14 = raspberryCooldowns.ContainsKey(num4) && unscaledTime8 < raspberryCooldowns[num4];
				if (flag14 && (!raspberryHideUntil.ContainsKey(num4) || unscaledTime8 >= raspberryHideUntil[num4]))
				{
					CreateMarker(val13, "raspberry_cooldown", val4, val5);
				}
				else if (!flag14)
				{
					CreateMarker(val13, "raspberry", val4, val5);
				}
			}
		}
		if (showBubbleRadar || showInsectRadar || showFishShadowRadar || showMeteorRadar)
		{
			GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
			Vector3 val14 = position;
			float num6 = 160f;
			GameObject[] array2 = array;
			foreach (GameObject val15 in array2)
			{
				if ((Object)(object)val15 == (Object)null || ((Object)val15).name == null || !val15.activeInHierarchy || Vector3.Distance(val14, val15.transform.position) > num6)
				{
					continue;
				}
				string lowerName = ((Object)val15).name.ToLowerInvariant();
				string text = null;
				if (showBubbleRadar && ShouldTrackBubbleObject(lowerName))
				{
					text = "bubble";
				}
				else if (showInsectRadar && ShouldTrackInsectObject(lowerName))
				{
					text = "insect";
				}
				else if (showFishShadowRadar && ShouldTrackFishShadowObject(lowerName))
				{
					text = "fishshadow";
				}
				else if (showMeteorRadar && ShouldTrackMeteorObject(lowerName))
				{
					text = "meteor";
				}
				if (text != null)
				{
					int instanceID = ((Object)val15).GetInstanceID();
					if (!trackedObjectMarkers.ContainsKey(instanceID))
					{
						CreateMarker(val15.transform.position, text, val4, val5, val15);
						RegisterTrackedMarkerForTarget(instanceID, val15);
					}
				}
			}
		}
		bool flag15 = val3 != null;
		if ((!IsAnyMushroomRadarEnabled() && !showFiddleheadRadar && !showTallMustardRadar && !showBurdockRadar && !showMustardGreensRadar) || !flag15)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		Il2CppReferenceArray<FieldInfo> fields = val3.GetIl2CppType().GetFields(val);
		for (int num8 = 0; num8 < ((Il2CppArrayBase<FieldInfo>)(object)fields).Count; num8++)
		{
			Object value = ((Il2CppArrayBase<FieldInfo>)(object)fields)[num8].GetValue(val3);
			Object val16;
			if (value == null)
			{
				val16 = null;
			}
			else
			{
				FieldInfo field2 = value.GetIl2CppType().GetField("_brgData", val);
				val16 = ((field2 != (FieldInfo)null) ? field2.GetValue(value) : null);
			}
			Object val17 = val16;
			Object val18;
			if (val17 == null)
			{
				val18 = null;
			}
			else
			{
				FieldInfo field3 = val17.GetIl2CppType().GetField("CycleEntities", val);
				val18 = ((field3 != (FieldInfo)null) ? field3.GetValue(val17) : null);
			}
			Object val19 = val18;
			if (val19 == null)
			{
				continue;
			}
			Type il2CppType = val19.GetIl2CppType();
			int num9 = ((Il2CppObjectBase)il2CppType.GetProperty("Count").GetValue(val19)).Unbox<int>();
			for (int num10 = 0; num10 < num9; num10++)
			{
				try
				{
					Object val20 = BoxInt(num10);
					Object val21 = ((MethodBase)il2CppType.GetMethod("get_Item")).Invoke(val19, new Il2CppReferenceArray<Object>((Object[])(object)new Object[1] { val20 }));
					string meshName = GetMeshName(val21, val);
					string text2 = meshName.ToLower();
					if (!text2.Contains("dynamicbush") || !ShouldShowForageMesh(text2))
					{
						continue;
					}
					FieldInfo field4 = val21.GetIl2CppType().GetField("blocks", val);
					Object val22 = ((field4 != (FieldInfo)null) ? field4.GetValue(val21) : null);
					if (val22 == null)
					{
						continue;
					}
					int num11 = ((Il2CppObjectBase)val22.GetIl2CppType().GetProperty("Count").GetValue(val22)).Unbox<int>();
					for (int num12 = 0; num12 < num11; num12++)
					{
						Object val23 = BoxInt(num12);
						Object block = ((MethodBase)val22.GetIl2CppType().GetMethod("get_Item")).Invoke(val22, new Il2CppReferenceArray<Object>((Object[])(object)new Object[1] { val23 }));
						Vector3 blockPos = GetBlockPos(block, val);
						string item = $"{blockPos.x:F1}{blockPos.z:F1}";
						if (!hashSet.Contains(item))
						{
							hashSet.Add(item);
							CreateMarker(blockPos, meshName, val4, val5);
						}
					}
				}
				catch (Exception ex)
				{
					MelonLogger.Msg($"Error processing item {num10}: {ex.Message}");
				}
			}
		}
	}

	private void CreateMarker(Vector3 pos, string meshName, Material xRay, Material bg, GameObject targetObject = null)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Expected O, but got Unknown
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Expected O, but got Unknown
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9a: Expected O, but got Unknown
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Expected O, but got Unknown
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		bool flag = meshName.Contains("step0") || meshName.Contains("_cooldown") || meshName == "blueberry_cooldown" || meshName == "raspberry_cooldown";
		string text = meshName.ToLower();
		string text2 = "Mushroom";
		string text3 = "▲";
		Color white = Color.white;
		Color color = default(Color);
		((Color)(ref color))._002Ector(0.5f, 0.5f, 0.5f, 0.7f);
		if (meshName == "blueberry" || meshName == "blueberry_cooldown")
		{
			text2 = "Blueberry";
			text3 = "●";
			((Color)(ref white))._002Ector(0.3f, 0.5f, 1f);
			((Color)(ref color))._002Ector(0.1f, 0.2f, 0.5f, 0.85f);
		}
		else if (meshName == "raspberry" || meshName == "raspberry_cooldown")
		{
			text2 = "Raspberry";
			text3 = "●";
			((Color)(ref white))._002Ector(1f, 0.3f, 0.4f);
			((Color)(ref color))._002Ector(0.5f, 0.1f, 0.15f, 0.85f);
		}
		else
		{
			switch (meshName)
			{
			case "bubble":
				text2 = "Bubble";
				text3 = "◯";
				((Color)(ref white))._002Ector(1f, 0.5f, 1f);
				((Color)(ref color))._002Ector(0.4f, 0.1f, 0.4f, 0.85f);
				break;
			case "insect":
				text2 = "Insect";
				text3 = "✦";
				((Color)(ref white))._002Ector(1f, 0.8f, 0.4f);
				((Color)(ref color))._002Ector(0.5f, 0.3f, 0.1f, 0.85f);
				break;
			default:
				if (meshName == "rare_tree_cooldown")
				{
					goto case "rare_tree";
				}
				goto IL_0221;
			case "rare_tree":
				{
					text2 = "Rare Tree";
					text3 = "★";
					((Color)(ref white))._002Ector(1f, 0.84f, 0f);
					((Color)(ref color))._002Ector(0.6f, 0.45f, 0.05f, 0.86f);
					goto IL_0221;
				}
				IL_0221:
				if (meshName == "apple_tree" || meshName == "apple_tree_cooldown")
				{
					text2 = "Apple Tree";
					text3 = "\ud83c\udf4e";
					((Color)(ref white))._002Ector(1f, 0.45f, 0.45f);
					((Color)(ref color))._002Ector(0.15f, 0.35f, 0.1f, 0.85f);
				}
				if (meshName == "orange_tree" || meshName == "orange_tree_cooldown")
				{
					text2 = "Mandarin Tree";
					text3 = "\ud83c\udf4a";
					((Color)(ref white))._002Ector(1f, 0.7f, 0.35f);
					((Color)(ref color))._002Ector(0.35f, 0.18f, 0.05f, 0.85f);
				}
				if (meshName == "tree" || meshName == "tree_cooldown")
				{
					text2 = "Tree";
					text3 = "●";
					((Color)(ref white))._002Ector(0.72f, 0.86f, 1f);
					((Color)(ref color))._002Ector(0.05f, 0.22f, 0.72f, 0.86f);
					break;
				}
				if (meshName == "fishshadow" || meshName == "fish")
				{
					text2 = "Fish Shadow";
					text3 = "\ud83d\udc1f";
					((Color)(ref white))._002Ector(0.2f, 0.6f, 1f);
					((Color)(ref color))._002Ector(0.05f, 0.2f, 0.5f, 0.85f);
					break;
				}
				if (meshName == "meteor")
				{
					text2 = "Meteor";
					text3 = "◆";
					((Color)(ref white))._002Ector(1f, 0.6f, 0.2f);
					((Color)(ref color))._002Ector(0.45f, 0.2f, 0.05f, 0.88f);
				}
				if (meshName == "stone" || meshName == "stone_cooldown")
				{
					text2 = "Stone";
					text3 = "◯";
					((Color)(ref white))._002Ector(0.7f, 0.7f, 0.7f);
					((Color)(ref color))._002Ector(0.2f, 0.2f, 0.2f, 0.85f);
				}
				if (meshName == "ore" || meshName == "ore_cooldown")
				{
					text2 = "Ore";
					text3 = "◆";
					((Color)(ref white))._002Ector(0.8f, 0.6f, 0.4f);
					((Color)(ref color))._002Ector(0.25f, 0.18f, 0.1f, 0.85f);
				}
				if (text.Contains("pleurotus"))
				{
					text2 = "Oyster";
					text3 = "▲";
					((Color)(ref white))._002Ector(0.5f, 1f, 1f);
					((Color)(ref color))._002Ector(0.1f, 0.4f, 0.4f, 0.85f);
				}
				else if (text.Contains("tricholoma"))
				{
					text2 = "Button";
					text3 = "▲";
					((Color)(ref white))._002Ector(0.6f, 1f, 0.6f);
					((Color)(ref color))._002Ector(0.15f, 0.4f, 0.15f, 0.85f);
				}
				else if (text.Contains("boletus"))
				{
					text2 = "Penny Bun";
					text3 = "▲";
					((Color)(ref white))._002Ector(0.9f, 0.7f, 1f);
					((Color)(ref color))._002Ector(0.35f, 0.2f, 0.5f, 0.85f);
				}
				else if (text.Contains("shiitake"))
				{
					text2 = "Shiitake";
					text3 = "▲";
					((Color)(ref white))._002Ector(1f, 0.7f, 0.5f);
					((Color)(ref color))._002Ector(0.5f, 0.25f, 0.1f, 0.85f);
				}
				else if (text.Contains("truffle"))
				{
					text2 = "Truffle";
					text3 = "◆";
					((Color)(ref white))._002Ector(1f, 1f, 0.5f);
					((Color)(ref color))._002Ector(0.5f, 0.5f, 0.1f, 0.85f);
				}
				else if (text.Contains("fiddlehead") || text.Contains("fiddle") || text.Contains("fern") || text.Contains("pterid") || text.Contains("bracken"))
				{
					text2 = "Fiddlehead";
					text3 = "\ud83c\udf3f";
					((Color)(ref white))._002Ector(0.6f, 0.95f, 0.6f);
					((Color)(ref color))._002Ector(0.15f, 0.45f, 0.15f, 0.85f);
				}
				else if (text.Contains("burdock"))
				{
					text2 = "Burdock";
					text3 = "◆";
					((Color)(ref white))._002Ector(0.86f, 0.72f, 0.48f);
					((Color)(ref color))._002Ector(0.38f, 0.26f, 0.12f, 0.85f);
				}
				else if (text.Contains("shepherdspurse") || (text.Contains("mustard") && text.Contains("green")) || text.Contains("mustard greens") || text.Contains("mustardgreens") || text.Contains("mustard_green") || text.Contains("mustardgreen") || text.Contains("greens"))
				{
					text2 = "Mustard Greens";
					text3 = "\ud83c\udf43";
					((Color)(ref white))._002Ector(0.58f, 0.95f, 0.52f);
					((Color)(ref color))._002Ector(0.14f, 0.42f, 0.14f, 0.85f);
				}
				else if (text.Contains("tall mustard") || text.Contains("tallmustard") || text.Contains("mustard"))
				{
					text2 = "Tall Mustard";
					text3 = "\ud83c\udf43";
					((Color)(ref white))._002Ector(0.7f, 1f, 0.5f);
					((Color)(ref color))._002Ector(0.2f, 0.45f, 0.12f, 0.85f);
				}
				break;
			}
		}
		if (text2 == "Mushroom" && text.Contains("dynamicbush") && !loggedUnknownForageMeshNames.Contains(meshName))
		{
			loggedUnknownForageMeshNames.Add(meshName);
			MelonLogger.Msg("[RadarDebug] Unmapped forage mesh: " + meshName);
		}
		if (flag)
		{
			((Color)(ref white))._002Ector(1f, 0.3f, 0.3f);
			((Color)(ref color))._002Ector(0.5f, 0.05f, 0.05f, 0.9f);
		}
		float startWidth;
		Color startColor;
		if (radarMarkerStyle == 1)
		{
			GameObject val = new GameObject("ItemMarker");
			val.transform.position = pos;
			val.transform.SetParent(radarContainer.transform);
			if ((Object)(object)targetObject != (Object)null)
			{
				((Object)val).name = "TrackedMarker_" + ((Object)targetObject).GetInstanceID();
				markerToTarget[val] = targetObject;
			}
			LineRenderer val2 = val.AddComponent<LineRenderer>();
			((Renderer)val2).material = xRay;
			val2.useWorldSpace = false;
			startWidth = (val2.endWidth = 0.08f);
			val2.startWidth = startWidth;
			int num2 = 48;
			val2.positionCount = num2 + 1;
			Color val3 = white;
			val3.a = 0.85f;
			startColor = (val2.endColor = val3);
			val2.startColor = startColor;
			float num3 = 0.8f;
			for (int i = 0; i <= num2; i++)
			{
				float num4 = (float)i / (float)num2 * 2f * (float)Math.PI;
				float num5 = Mathf.Cos(num4) * num3;
				float num6 = Mathf.Sin(num4) * num3;
				val2.SetPosition(i, new Vector3(num5, 0.1f, num6));
			}
			GameObject val5 = new GameObject("LabelAnchor");
			val5.transform.SetParent(val.transform);
			val5.transform.localPosition = new Vector3(0f, 1.8f, 0f);
			GameObject val6 = new GameObject("Text");
			TextMesh val7 = val6.AddComponent<TextMesh>();
			val6.transform.SetParent(val5.transform);
			val6.transform.localPosition = Vector3.zero;
			val7.text = text2;
			val7.color = white;
			val7.fontStyle = (FontStyle)1;
			val7.fontSize = 85;
			val7.characterSize = 0.06f;
			val7.anchor = (TextAnchor)4;
			return;
		}
		GameObject val8 = new GameObject("ItemMarker");
		val8.transform.position = pos;
		val8.transform.SetParent(radarContainer.transform);
		if ((Object)(object)targetObject != (Object)null)
		{
			((Object)val8).name = "TrackedMarker_" + ((Object)targetObject).GetInstanceID();
			markerToTarget[val8] = targetObject;
		}
		LineRenderer obj = val8.AddComponent<LineRenderer>();
		((Renderer)obj).material = xRay;
		obj.useWorldSpace = false;
		startWidth = (obj.endWidth = 0.08f);
		obj.startWidth = startWidth;
		obj.positionCount = 5;
		white.a = 0.8f;
		startColor = (obj.endColor = white);
		obj.startColor = startColor;
		obj.SetPosition(0, new Vector3(-0.6f, 0.1f, -0.6f));
		obj.SetPosition(1, new Vector3(0.6f, 0.1f, -0.6f));
		obj.SetPosition(2, new Vector3(0.6f, 0.1f, 0.6f));
		obj.SetPosition(3, new Vector3(-0.6f, 0.1f, 0.6f));
		obj.SetPosition(4, new Vector3(-0.6f, 0.1f, -0.6f));
		GameObject val10 = new GameObject("LabelAnchor");
		val10.transform.SetParent(val8.transform);
		val10.transform.localPosition = new Vector3(0f, 1.8f, 0f);
		GameObject obj2 = GameObject.CreatePrimitive((PrimitiveType)5);
		Object.Destroy((Object)(object)obj2.GetComponent<MeshCollider>());
		obj2.transform.SetParent(val10.transform);
		obj2.transform.localPosition = Vector3.zero;
		obj2.transform.localScale = new Vector3(3.2f, 1.1f, 1f);
		((Renderer)obj2.GetComponent<MeshRenderer>()).material = bg;
		((Renderer)obj2.GetComponent<MeshRenderer>()).material.color = color;
		GameObject obj3 = GameObject.CreatePrimitive((PrimitiveType)5);
		Object.Destroy((Object)(object)obj3.GetComponent<MeshCollider>());
		obj3.transform.SetParent(val10.transform);
		obj3.transform.localPosition = new Vector3(0f, 0f, 0.01f);
		obj3.transform.localScale = new Vector3(3.3f, 1.2f, 1f);
		((Renderer)obj3.GetComponent<MeshRenderer>()).material = bg;
		((Renderer)obj3.GetComponent<MeshRenderer>()).material.color = new Color(white.r * 0.8f, white.g * 0.8f, white.b * 0.8f, 0.6f);
		GameObject val11 = new GameObject("Text");
		TextMesh val12 = val11.AddComponent<TextMesh>();
		val11.transform.SetParent(val10.transform);
		val11.transform.localPosition = new Vector3(0f, 0f, -0.05f);
		val12.text = (flag ? (text3 + " " + text2 + " [CD]") : (text3 + " " + text2));
		val12.color = white;
		val12.fontStyle = (FontStyle)1;
		val12.fontSize = 55;
		val12.characterSize = 0.065f;
		val12.anchor = (TextAnchor)4;
	}

	private void UpdateMarkers()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)radarContainer == (Object)null)
		{
			return;
		}
		Camera main = Camera.main;
		if ((Object)(object)main == (Object)null)
		{
			return;
		}
		Transform transform = ((Component)main).transform;
		Vector3 position = transform.position;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			GameObject gameObject = ((Component)child).gameObject;
			if (Vector3.Distance(position, child.position) > 75f)
			{
				Object.Destroy((Object)(object)gameObject);
				if (((Object)gameObject).name.StartsWith("TrackedMarker_"))
				{
					RemoveTrackedMarkerMapping(gameObject);
				}
				continue;
			}
			if (((Object)gameObject).name.StartsWith("TrackedMarker_"))
			{
				GameObject val = null;
				foreach (KeyValuePair<GameObject, GameObject> item in markerToTarget)
				{
					if ((Object)(object)item.Key != (Object)null && ((Object)item.Key).name == ((Object)gameObject).name)
					{
						val = item.Value;
						break;
					}
				}
				string lowerName = (((Object)(object)val != (Object)null && ((Object)val).name != null) ? ((Object)val).name.ToLowerInvariant() : string.Empty);
				if ((Object)(object)val != (Object)null && ShouldTrackInsectObject(lowerName) && !showInsectRadar)
				{
					Object.Destroy((Object)(object)gameObject);
					RemoveTrackedMarkerMapping(gameObject);
					continue;
				}
				if ((Object)(object)val != (Object)null && ShouldTrackFishShadowObject(lowerName) && !showFishShadowRadar)
				{
					Object.Destroy((Object)(object)gameObject);
					RemoveTrackedMarkerMapping(gameObject);
					continue;
				}
				if ((Object)(object)val != (Object)null && ShouldTrackMeteorObject(lowerName) && !showMeteorRadar)
				{
					Object.Destroy((Object)(object)gameObject);
					RemoveTrackedMarkerMapping(gameObject);
					continue;
				}
				if ((Object)(object)val != (Object)null && val.activeInHierarchy)
				{
					child.position = val.transform.position;
				}
				else
				{
					Object.Destroy((Object)(object)gameObject);
					RemoveTrackedMarkerMapping(gameObject);
				}
			}
			Transform val2 = child.Find("LabelAnchor");
			if (!((Object)(object)val2 != (Object)null))
			{
				continue;
			}
			val2.LookAt(transform);
			val2.Rotate(0f, 180f, 0f);
			TextMesh componentInChildren = ((Component)val2).GetComponentInChildren<TextMesh>();
			if ((Object)(object)componentInChildren != (Object)null)
			{
				float num = Vector3.Distance(transform.position, child.position);
				string[] array = componentInChildren.text.Split(new char[1] { '\n' }, StringSplitOptions.None);
				if (array.Length != 0)
				{
					componentInChildren.text = $"{array[0]}\n{num:F0}m";
				}
			}
		}
	}

	private void RemoveTrackedMarkerMapping(GameObject marker)
	{
		if ((Object)(object)marker == (Object)null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, GameObject> item in markerToTarget.ToList())
		{
			if ((Object)(object)item.Key != (Object)null && ((Object)item.Key).name == ((Object)marker).name)
			{
				markerToTarget.Remove(item.Key);
				break;
			}
		}
		int num = -1;
		foreach (KeyValuePair<int, GameObject> trackedObjectMarker in trackedObjectMarkers)
		{
			if ((Object)(object)trackedObjectMarker.Value == (Object)(object)marker)
			{
				num = trackedObjectMarker.Key;
				break;
			}
		}
		if (num != -1)
		{
			trackedObjectMarkers.Remove(num);
		}
	}

	private void RegisterTrackedMarkerForTarget(int instanceId, GameObject target)
	{
		if ((Object)(object)target == (Object)null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, GameObject> item in markerToTarget)
		{
			if ((Object)(object)item.Value == (Object)(object)target && (Object)(object)item.Key != (Object)null)
			{
				trackedObjectMarkers[instanceId] = item.Key;
				return;
			}
		}
		foreach (KeyValuePair<GameObject, GameObject> item2 in markerToTarget)
		{
			if (!((Object)(object)item2.Key == (Object)null) && !((Object)(object)item2.Value == (Object)null) && ((Object)item2.Value).GetInstanceID() == instanceId)
			{
				trackedObjectMarkers[instanceId] = item2.Key;
				return;
			}
		}
		if (!((Object)(object)radarContainer != (Object)null))
		{
			return;
		}
		string text = "TrackedMarker_" + instanceId;
		for (int i = 0; i < radarContainer.transform.childCount; i++)
		{
			Transform child = radarContainer.transform.GetChild(i);
			if (!((Object)(object)child == (Object)null) && !((Object)(object)((Component)child).gameObject == (Object)null))
			{
				GameObject gameObject = ((Component)child).gameObject;
				if (((Object)gameObject).name == text)
				{
					trackedObjectMarkers[instanceId] = gameObject;
					markerToTarget[gameObject] = target;
					break;
				}
			}
		}
	}

	private void EnsureRadarMaterials()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if ((Object)(object)radarLineMaterial == (Object)null)
		{
			radarLineMaterial = new Material(Shader.Find("Hidden/Internal-Colored"));
			radarLineMaterial.SetInt("_ZTest", 0);
		}
		if ((Object)(object)radarFillMaterial == (Object)null)
		{
			radarFillMaterial = new Material(Shader.Find("Hidden/Internal-Colored"));
			radarFillMaterial.SetInt("_ZTest", 0);
			radarFillMaterial.SetInt("_SrcBlend", 5);
			radarFillMaterial.SetInt("_DstBlend", 10);
			radarFillMaterial.SetInt("_ZWrite", 0);
		}
	}

	private string GetMeshName(Object group, BindingFlags flags)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			FieldInfo field = group.GetIl2CppType().GetField("meshInfo", flags);
			Object val = ((field != (FieldInfo)null) ? field.GetValue(group) : null);
			Object val2;
			if (val == null)
			{
				val2 = null;
			}
			else
			{
				FieldInfo field2 = val.GetIl2CppType().GetField("lodMesh", flags);
				val2 = ((field2 != (FieldInfo)null) ? field2.GetValue(val) : null);
			}
			Object val3 = val2;
			if (val3 == null)
			{
				return "";
			}
			MethodInfo method = val3.GetIl2CppType().GetMethod("GetValue", new Il2CppReferenceArray<Type>((Type[])(object)new Type[1] { Type.GetType("System.Int32") }));
			if (method == (MethodInfo)null)
			{
				return "";
			}
			Object val4 = ((MethodBase)method).Invoke(val3, new Il2CppReferenceArray<Object>((Object[])(object)new Object[1] { BoxInt(0) }));
			Mesh val5 = ((val4 != null) ? ((Il2CppObjectBase)val4).TryCast<Mesh>() : null);
			return (((Object)(object)val5 != (Object)null) ? ((Object)val5).name : null) ?? "";
		}
		catch
		{
			return "";
		}
	}

	private Vector3 GetBlockPos(Object block, BindingFlags flags)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		FieldInfo field = block.GetIl2CppType().GetField("aabb", flags);
		Object val = ((field != (FieldInfo)null) ? field.GetValue(block) : null);
		Object val2;
		if (val == null)
		{
			val2 = null;
		}
		else
		{
			FieldInfo field2 = val.GetIl2CppType().GetField("m_Center", flags);
			val2 = ((field2 != (FieldInfo)null) ? field2.GetValue(val) : null);
		}
		Object val3 = val2;
		float num = ((Il2CppObjectBase)val3.GetIl2CppType().GetField("x").GetValue(val3)).Unbox<float>();
		float num2 = ((Il2CppObjectBase)val3.GetIl2CppType().GetField("y").GetValue(val3)).Unbox<float>();
		float num3 = ((Il2CppObjectBase)val3.GetIl2CppType().GetField("z").GetValue(val3)).Unbox<float>();
		return new Vector3(num, num2, num3);
	}

	private Object BoxInt(int val)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Int32 val2 = new Int32
		{
			m_value = val
		};
		return ((Int32)(ref val2)).BoxIl2CppObject();
	}

	private void ApplyCameraFOV()
	{
		if ((Object)(object)mainCamera == (Object)null)
		{
			mainCamera = Camera.main;
			if ((Object)(object)mainCamera != (Object)null && originalFOV < 0f)
			{
				originalFOV = mainCamera.fieldOfView;
				liveCameraFOVBase = originalFOV;
			}
		}
		if ((Object)(object)mainCamera != (Object)null)
		{
			float fieldOfView = mainCamera.fieldOfView;
			if (liveCameraFOVBase < 0f)
			{
				liveCameraFOVBase = fieldOfView;
			}
			if (lastAppliedCustomCameraFOV < 0f || Mathf.Abs(fieldOfView - lastAppliedCustomCameraFOV) > 0.05f)
			{
				liveCameraFOVBase = fieldOfView;
			}
			float num = ((originalFOV >= 0f) ? (cameraFOV - originalFOV) : 0f);
			float num2 = liveCameraFOVBase + num;
			if (Mathf.Abs(fieldOfView - num2) > 0.01f)
			{
				mainCamera.fieldOfView = num2;
			}
			lastAppliedCustomCameraFOV = num2;
		}
	}

	private void RestoreCameraFOV()
	{
		if ((Object)(object)mainCamera == (Object)null || !Object.op_Implicit((Object)(object)mainCamera))
		{
			mainCamera = Camera.main;
		}
		if ((Object)(object)mainCamera != (Object)null)
		{
			float num = ((liveCameraFOVBase >= 0f) ? liveCameraFOVBase : originalFOV);
			if (num >= 0f)
			{
				mainCamera.fieldOfView = num;
			}
		}
		lastAppliedCustomCameraFOV = -1f;
	}

	private void Cleanup()
	{
		if ((Object)(object)radarContainer != (Object)null)
		{
			Object.Destroy((Object)(object)radarContainer);
			radarContainer = null;
		}
		if ((Object)(object)radarLineMaterial != (Object)null)
		{
			Object.Destroy((Object)(object)radarLineMaterial);
			radarLineMaterial = null;
		}
		if ((Object)(object)radarFillMaterial != (Object)null)
		{
			Object.Destroy((Object)(object)radarFillMaterial);
			radarFillMaterial = null;
		}
		markerToTarget.Clear();
		trackedObjectMarkers.Clear();
	}

	private void VacuumBirds()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		Transform transform = val.transform;
		Vector3 position = transform.position + transform.forward * 3f;
		position.y = transform.position.y;
		GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
		foreach (GameObject val2 in array)
		{
			if (!((Object)(object)val2 == (Object)null) && ((Object)val2).name != null)
			{
				string text = ((Object)val2).name.ToLower();
				if (text.Contains("p_bird") && !text.Contains("birdscanner"))
				{
					val2.transform.position = position;
				}
			}
		}
	}

	private float DrawTeleportTab(int startY)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		if (teleportSubTab == 0)
		{
			RefreshAutoHomePosition();
			GameObject val = GameObject.Find("p_player_skeleton(Clone)");
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Home Position");
			num += 25;
			GUI.enabled = homePositionSet || autoHomePositionValid;
			if (DrawPrimaryActionButton(new Rect(20f, (float)num, 125f, 35f), "TP Home"))
			{
				TeleportToHome();
			}
			GUI.enabled = true;
			num += 45;
			if (homePositionSet && !autoHomePositionValid)
			{
				GUI.color = Color.green;
				GUI.Label(new Rect(20f, (float)num, 340f, 20f), $"Home Set: ({homePosition.x:F1}, {homePosition.y:F1}, {homePosition.z:F1})");
			}
			GUI.color = Color.white;
			if (homePositionSet && !autoHomePositionValid)
			{
				num += 25;
			}
			if ((Object)(object)val == (Object)null && !autoHomePositionValid)
			{
				GUI.color = Color.yellow;
				GUI.Label(new Rect(20f, (float)num, 340f, 20f), "Not Ready");
			}
			else if (!string.IsNullOrEmpty(autoHomeStatus))
			{
				GUI.color = (Color)(autoHomePositionValid ? new Color(0.45f, 1f, 1f) : Color.yellow);
				GUI.Label(new Rect(20f, (float)num, 340f, 20f), autoHomeStatus);
			}
			else if (OverridePlayerPosition)
			{
				GUI.color = Color.yellow;
				GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Teleporting...");
			}
			else
			{
				GUI.color = Color.green;
				GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Ready to Travel");
			}
			GUI.color = Color.white;
			num += 30;
			if ((Object)(object)val != (Object)null)
			{
				Vector3 position = val.transform.position;
				if (GUI.Button(new Rect(20f, (float)num, 140f, 28f), "Copy Position"))
				{
					GUIUtility.systemCopyBuffer = $"{position.x:F3},{position.y:F3},{position.z:F3}";
					customTPX = position.x.ToString("F3");
					customTPY = position.y.ToString("F3");
					customTPZ = position.z.ToString("F3");
					AddMenuNotification("Current position copied to clipboard and XYZ fields", new Color(0.55f, 0.88f, 1f));
				}
				num += 34;
				GUI.Label(new Rect(20f, (float)num, 340f, 40f), $"Current Position:\n({position.x:F1}, {position.y:F1}, {position.z:F1})");
			}
			else
			{
				GUI.Label(new Rect(20f, (float)num, 340f, 40f), "Current Position:\nPlayer not found");
			}
			return (float)num + 60f;
		}
		float num2 = 20f;
		float num3 = num;
		float num4 = 440f;
		if (teleportSubTab == 1)
		{
			int num5 = num;
			for (int i = 0; i < animalCareLocations.Length; i++)
			{
				Vector3 val2 = animalCareLocations[i];
				string text = ((i < animalCareLocationNames.Length && !string.IsNullOrWhiteSpace(animalCareLocationNames[i])) ? animalCareLocationNames[i] : $"Animal Care #{i + 1}");
				if (GUI.Button(new Rect(num2, (float)num5, num4, 40f), $"{text}\n({val2.x:F0}, {val2.y:F0}, {val2.z:F0})"))
				{
					TeleportToLocation(val2);
				}
				num5 += 45;
			}
			return (float)num5 + 20f;
		}
		if (teleportSubTab == 3)
		{
			int num6 = num;
			foreach (KeyValuePair<string, Vector3> fastTravelLocation in fastTravelLocations)
			{
				if (GUI.Button(new Rect(num2, (float)num6, num4, 40f), $"{fastTravelLocation.Key}\n({fastTravelLocation.Value.x:F0}, {fastTravelLocation.Value.y:F0}, {fastTravelLocation.Value.z:F0})"))
				{
					TeleportToLocation(fastTravelLocation.Value);
				}
				num6 += 45;
			}
			return (float)num6 + 20f;
		}
		if (teleportSubTab == 2)
		{
			int num7 = num;
			foreach (KeyValuePair<string, Vector3> npcLocation in npcLocations)
			{
				if (GUI.Button(new Rect(num2, (float)num7, num4, 40f), $"{npcLocation.Key}\n({npcLocation.Value.x:F0}, {npcLocation.Value.y:F0}, {npcLocation.Value.z:F0})"))
				{
					TeleportToLocation(npcLocation.Value);
				}
				num7 += 45;
			}
			return (float)num7 + 20f;
		}
		if (teleportSubTab == 4)
		{
			int num8 = num;
			foreach (KeyValuePair<string, Vector3> eventLocation in eventLocations)
			{
				if (GUI.Button(new Rect(num2, (float)num8, num4, 40f), $"{eventLocation.Key}\n({eventLocation.Value.x:F0}, {eventLocation.Value.y:F0}, {eventLocation.Value.z:F0})"))
				{
					TeleportToLocation(eventLocation.Value);
				}
				num8 += 45;
			}
			return (float)num8 + 20f;
		}
		if (teleportSubTab == 5)
		{
			int num9 = num;
			for (int j = 0; j < houseLocations.Length; j++)
			{
				Vector3 val3 = houseLocations[j];
				if (GUI.Button(new Rect(num2, (float)num9, num4, 40f), $"House Slot #{j + 1}\n({val3.x:F0}, {val3.y:F0}, {val3.z:F0})"))
				{
					TeleportToLocation(val3);
				}
				num9 += 45;
			}
			return (float)num9 + 20f;
		}
		if (teleportSubTab == 6)
		{
			GUI.Label(new Rect(num2, num3 + 8f, 40f, 25f), "Name:");
			customTeleportName = GUI.TextField(new Rect(num2 + 45f, num3 + 8f, 160f, 25f), customTeleportName);
			if (GUI.Button(new Rect(num2 + 212f, num3 + 8f, 70f, 25f), "Save"))
			{
				GameObject val4 = GameObject.Find("p_player_skeleton(Clone)");
				if ((Object)(object)val4 != (Object)null)
				{
					customTeleportList.Add(new CustomTeleportEntry
					{
						name = customTeleportName,
						position = val4.transform.position
					});
					SaveCustomTeleports();
				}
			}
			int num10 = (int)(num3 + 46f);
			if (customTeleportList.Count > 0)
			{
				GUI.Label(new Rect(num2, (float)num10, 260f, 22f), "Saved Teleports");
				num10 += 24;
				for (int k = 0; k < customTeleportList.Count; k++)
				{
					CustomTeleportEntry customTeleportEntry = customTeleportList[k];
					if (GUI.Button(new Rect(num2, (float)num10, 320f, 32f), customTeleportEntry.name))
					{
						TeleportToLocation(customTeleportEntry.position);
					}
					if (DrawDangerActionButton(new Rect(num2 + 328f, (float)num10, 70f, 32f), "DEL"))
					{
						customTeleportList.RemoveAt(k);
						SaveCustomTeleports();
						break;
					}
					num10 += 38;
				}
			}
			return (float)num10 + 20f;
		}
		if (teleportSubTab == 7)
		{
			GUI.Label(new Rect(num2, num3 + 8f, 260f, 24f), "Direct XYZ Teleport");
			GUI.Label(new Rect(num2, num3 + 40f, 18f, 25f), "X:");
			customTPX = GUI.TextField(new Rect(num2 + 18f, num3 + 40f, 90f, 25f), customTPX);
			GUI.Label(new Rect(num2 + 118f, num3 + 40f, 18f, 25f), "Y:");
			customTPY = GUI.TextField(new Rect(num2 + 136f, num3 + 40f, 90f, 25f), customTPY);
			GUI.Label(new Rect(num2 + 236f, num3 + 40f, 18f, 25f), "Z:");
			customTPZ = GUI.TextField(new Rect(num2 + 254f, num3 + 40f, 90f, 25f), customTPZ);
			if (GUI.Button(new Rect(num2, num3 + 78f, 344f, 32f), "Teleport to XYZ") && float.TryParse(customTPX, out var result) && float.TryParse(customTPY, out var result2) && float.TryParse(customTPZ, out var result3))
			{
				TeleportToLocation(new Vector3(result, result2, result3));
			}
			return num3 + 130f;
		}
		return num3 + 20f;
	}

	private void SetHomePosition()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Msg("Player not found!");
			return;
		}
		homePosition = val.transform.position;
		homePositionSet = true;
		autoHomeStatus = "Manual home saved";
		MelonLogger.Msg($"[HOME] Home position set to: {homePosition}");
	}

	private void TeleportToHome()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		RefreshAutoHomePosition(force: true);
		if (autoHomePositionValid)
		{
			TeleportToLocation(autoHomePosition);
			autoHomeStatus = "Home Ready";
			MelonLogger.Msg($"[HOME] Teleported to auto home [{autoHomeNetId}]: {autoHomePosition}");
		}
		else if (homePositionSet)
		{
			TeleportToLocation(homePosition);
			autoHomeStatus = "Teleported to manual home";
			MelonLogger.Msg($"[HOME] Teleported to home: {homePosition}");
		}
		else
		{
			MelonLogger.Msg("[HOME] Home position not set!");
			autoHomeStatus = "Auto home unavailable";
		}
	}

	private void RotateCameraAroundPlayer(float degrees = 180f)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/Main Camera");
		if ((Object)(object)val == (Object)null || (Object)(object)val2 == (Object)null)
		{
			MelonLogger.Msg("[CAMERA] Failed to rotate - player or camera not found");
			return;
		}
		Vector3 position = val.transform.position;
		Vector3 val3 = val2.transform.position - position;
		float num = degrees * Mathf.Deg2Rad;
		float num2 = val3.x * Mathf.Cos(num) - val3.z * Mathf.Sin(num);
		float num3 = val3.x * Mathf.Sin(num) + val3.z * Mathf.Cos(num);
		Vector3 val4 = default(Vector3);
		((Vector3)(ref val4))._002Ector(num2, val3.y, num3);
		Vector3 val5 = position + val4;
		Vector3 val6 = position - val5;
		if (val6 != Vector3.zero)
		{
			CameraOverrideRot = Quaternion.LookRotation(val6);
		}
		CameraOverridePos = val5;
		OverrideCameraPosition = true;
		cameraOverrideFramesRemaining = 60;
	}

	private void RefreshAutoHomePosition(bool force = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		float unscaledTime = Time.unscaledTime;
		if (force || !(unscaledTime < autoHomeResolveNextAt))
		{
			autoHomeResolveNextAt = unscaledTime + 2f;
			if (TryResolveCurrentHomePosition(out var position, out var homeNetId, out var status))
			{
				autoHomePosition = position;
				autoHomeNetId = homeNetId;
				autoHomePositionValid = true;
				autoHomeStatus = "Home Ready";
			}
			else
			{
				autoHomePositionValid = false;
				autoHomeNetId = 0u;
				autoHomeStatus = status;
			}
		}
	}

	private bool TryResolveCurrentHomePosition(out Vector3 position, out uint homeNetId, out string status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		homeNetId = 0u;
		status = "Auto home unavailable";
		string empty = string.Empty;
		uint selfPlayerNetId = 0u;
		if (TryResolveSelfPlayerNetId(out selfPlayerNetId) && selfPlayerNetId != 0)
		{
			object obj = TryResolveFieldByOwnerId(selfPlayerNetId);
			if (obj == null)
			{
				status = $"Auto home: owner path null [self={selfPlayerNetId}]";
			}
			else
			{
				status = "Auto home: owner path found [" + obj.GetType().Name + "]";
			}
			if (TryExtractHomePosition(obj, out position))
			{
				if (TryGetUIntMember(obj, "homeNetId", out var value))
				{
					homeNetId = value;
				}
				status = "Home Ready";
				return true;
			}
			if (obj != null)
			{
				status = "Auto home: owner extract failed [" + obj.GetType().Name + "]";
			}
			if (TryResolveHomePositionMono(selfPlayerNetId, out position, out var resolvedHomeNetId, out var status2))
			{
				if (resolvedHomeNetId != 0)
				{
					homeNetId = resolvedHomeNetId;
				}
				else
				{
					TryResolveCurrentHomeNetIdMono(out homeNetId);
				}
				status = "Home Ready";
				return true;
			}
			status = status2;
			empty = status2;
		}
		else
		{
			status = "Auto home: self player id unavailable";
		}
		if (!TryResolveCurrentHomeNetIdMono(out homeNetId))
		{
			Type type = FindLoadedType("XDTDataAndProtocol.PlayerDataCenter", "PlayerDataCenter");
			if (type == null)
			{
				status = "Auto home: PlayerDataCenter not found";
				return false;
			}
			FieldInfo field = type.GetField("homeNetId", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				status = "Auto home: homeNetId not found";
				return false;
			}
			object value2 = field.GetValue(null);
			if (!(value2 is uint))
			{
				status = "Auto home: invalid homeNetId";
				return false;
			}
			homeNetId = (uint)value2;
		}
		if (homeNetId == 0)
		{
			status = "Auto home: homeNetId=0";
			return false;
		}
		if (TryResolveHomePositionMono(0u, out position, out var resolvedHomeNetId2, out var status3))
		{
			if (resolvedHomeNetId2 != 0)
			{
				homeNetId = resolvedHomeNetId2;
			}
			status = "Home Ready";
			return true;
		}
		empty = status3;
		Type type2 = FindLoadedType("XDTLevelAndEntity.BaseSystem.EntitiesManager.Entities", "Entities");
		if (type2 != null)
		{
			object obj2 = null;
			PropertyInfo property = type2.GetProperty("fieldSystem", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				obj2 = property.GetValue(null, null);
			}
			else
			{
				FieldInfo field2 = type2.GetField("fieldSystem", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (field2 != null)
				{
					obj2 = field2.GetValue(null);
				}
			}
			if (obj2 != null)
			{
				MethodInfo methodInfo = obj2.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault(delegate(MethodInfo m)
				{
					if (m.Name != "GetField")
					{
						return false;
					}
					ParameterInfo[] parameters = m.GetParameters();
					return parameters.Length == 1 && parameters[0].ParameterType == typeof(uint);
				});
				if (methodInfo != null)
				{
					object obj3 = methodInfo.Invoke(obj2, new object[1] { homeNetId });
					if (obj3 != null)
					{
						status = "Auto home: GetField found [" + obj3.GetType().Name + "]";
					}
					else
					{
						status = $"Auto home: GetField null [{homeNetId}]";
					}
					if (TryExtractHomePosition(obj3, out position))
					{
						status = "Home Ready";
						return true;
					}
					if (obj3 != null)
					{
						status = "Auto home: GetField extract failed [" + obj3.GetType().Name + "]";
					}
				}
				else
				{
					status = "Auto home: fieldSystem.GetField missing";
				}
			}
			else
			{
				status = "Auto home: fieldSystem unavailable";
			}
		}
		else
		{
			status = "Auto home: Entities type unavailable";
		}
		Type type3 = FindLoadedType("XDTLevelAndEntity.GameplaySystem.CraftingSystem.FieldComponent", "FieldComponent");
		if (type3 != null)
		{
			Type type4 = Type.GetType(type3.AssemblyQualifiedName);
			if (type4 != (Type)null)
			{
				Object[] array = Il2CppArrayBase<Object>.op_Implicit((Il2CppArrayBase<Object>)(object)Resources.FindObjectsOfTypeAll(type4));
				foreach (Object val in array)
				{
					if (!(val == (Object)null))
					{
						object obj4 = val;
						if (TryGetUIntMember(obj4, "homeNetId", out var value3) && value3 == homeNetId && TryExtractHomePosition(obj4, out position))
						{
							status = "Home Ready";
							return true;
						}
						if (TryGetUIntMember(obj4, "homeNetId", out value3) && value3 == homeNetId)
						{
							status = "Auto home: il2cpp match extract failed [" + obj4.GetType().Name + "]";
						}
					}
				}
			}
			else
			{
				status = "Auto home: FieldComponent il2cpp type unavailable";
			}
		}
		else
		{
			status = "Auto home: FieldComponent type unavailable";
		}
		if (status == "Auto home unavailable" || status == "Auto home: self player id unavailable")
		{
			status = $"Auto home: field {homeNetId} not found";
		}
		if (!string.IsNullOrEmpty(empty) && (status == "Auto home: Entities type unavailable" || status == "Auto home: FieldComponent type unavailable" || status == "Auto home: FieldComponent il2cpp type unavailable"))
		{
			status = empty;
		}
		return false;
	}

	private unsafe bool TryResolveHomePositionMono(uint ownerId, out Vector3 position, out uint resolvedHomeNetId, out string status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		resolvedHomeNetId = 0u;
		status = "Auto home: mono resolve unavailable";
		if (!EnsureAuraMonoApiReady() || !AttachAuraMonoThread() || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null || auraMonoObjectGetClass == null || auraMonoClassGetFieldFromName == null || auraMonoFieldGetValueObject == null)
		{
			return false;
		}
		IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTLevelAndEntity", "XDTLevelAndEntity.dll" });
		IntPtr intPtr2 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, "XDTLevelAndEntity.GameplaySystem.HomeLand", "HomelandEntitySystem") : IntPtr.Zero);
		if (intPtr2 == IntPtr.Zero)
		{
			intPtr2 = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.GameplaySystem.HomeLand", "HomelandEntitySystem");
		}
		if (intPtr2 == IntPtr.Zero)
		{
			status = "Auto home: HomelandEntitySystem mono missing";
			return false;
		}
		IntPtr intPtr3 = IntPtr.Zero;
		if (ownerId != 0)
		{
			IntPtr intPtr4 = auraMonoClassGetMethodFromName(intPtr2, "GetPlayerField", 1);
			if (intPtr4 != IntPtr.Zero)
			{
				IntPtr exc = IntPtr.Zero;
				uint num = ownerId;
				IntPtr* ptr = stackalloc IntPtr[1];
				*ptr = (IntPtr)(&num);
				intPtr3 = auraMonoRuntimeInvoke(intPtr4, IntPtr.Zero, (IntPtr)ptr, ref exc);
			}
		}
		if (intPtr3 == IntPtr.Zero)
		{
			IntPtr intPtr5 = auraMonoClassGetMethodFromName(intPtr2, "GetSelfField", 0);
			if (intPtr5 != IntPtr.Zero)
			{
				IntPtr exc2 = IntPtr.Zero;
				intPtr3 = auraMonoRuntimeInvoke(intPtr5, IntPtr.Zero, IntPtr.Zero, ref exc2);
			}
		}
		if (intPtr3 == IntPtr.Zero)
		{
			status = ((ownerId != 0) ? $"Auto home: mono owner field null [self={ownerId}]" : "Auto home: mono self field null");
			return false;
		}
		if (!TryGetMonoUInt32FromObjectMember(intPtr3, "entity", "netId", out resolvedHomeNetId))
		{
			TryGetMonoUInt32Member(intPtr3, "homeNetId", out resolvedHomeNetId);
		}
		if (TryExtractHomePositionMonoObject(intPtr3, out position))
		{
			return true;
		}
		status = "Auto home: mono extract failed";
		return false;
	}

	private bool TryExtractHomePositionMonoObject(IntPtr obj, out Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		if (obj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetFieldFromName == null || auraMonoFieldGetValueObject == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		if ((TryGetMonoObjectMember(obj, "fieldComponent", out var valueObj) || TryGetMonoObjectMember(obj, "_fieldComponent", out valueObj)) && TryExtractHomePositionMonoObject(valueObj, out position))
		{
			return true;
		}
		if (TryGetMonoVector3Member(obj, "position", out position))
		{
			return true;
		}
		if (TryGetMonoBoundsCenterMember(obj, "Bounds", out position) || TryGetMonoBoundsCenterMember(obj, "LocalBounds", out position))
		{
			return true;
		}
		if ((TryGetMonoObjectMember(obj, "entity", out var valueObj2) || TryGetMonoObjectMember(obj, "_entity", out valueObj2)) && TryExtractHomePositionMonoObject(valueObj2, out position))
		{
			return true;
		}
		if ((TryGetMonoObjectMember(obj, "transform", out var valueObj3) || TryGetMonoObjectMember(obj, "_transform", out valueObj3)) && TryExtractHomePositionMonoObject(valueObj3, out position))
		{
			return true;
		}
		return false;
	}

	private bool TryGetMonoObjectMember(IntPtr obj, string memberName, out IntPtr valueObj)
	{
		valueObj = IntPtr.Zero;
		IntPtr intPtr = auraMonoObjectGetClass(obj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr2 = auraMonoClassGetFieldFromName(intPtr, memberName);
		if (intPtr2 != IntPtr.Zero)
		{
			valueObj = auraMonoFieldGetValueObject(auraMonoRootDomain, intPtr2, obj);
			if (valueObj != IntPtr.Zero)
			{
				return true;
			}
		}
		IntPtr intPtr3 = auraMonoClassGetMethodFromName(intPtr, "get_" + memberName, 0);
		if (intPtr3 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		valueObj = auraMonoRuntimeInvoke(intPtr3, obj, IntPtr.Zero, ref exc);
		if (exc == IntPtr.Zero)
		{
			return valueObj != IntPtr.Zero;
		}
		return false;
	}

	private unsafe bool TryGetMonoVector3Member(IntPtr obj, string memberName, out Vector3 value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		value = Vector3.zero;
		if (!TryGetMonoObjectMember(obj, memberName, out var valueObj) || valueObj == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectUnbox(valueObj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		value = (Vector3)(*(void*)intPtr);
		return true;
	}

	private bool TryGetMonoUInt32FromObjectMember(IntPtr obj, string objectMemberName, string valueMemberName, out uint value)
	{
		value = 0u;
		if (TryGetMonoObjectMember(obj, objectMemberName, out var valueObj))
		{
			return TryGetMonoUInt32Member(valueObj, valueMemberName, out value);
		}
		return false;
	}

	private unsafe bool TryGetMonoUInt32Member(IntPtr obj, string memberName, out uint value)
	{
		value = 0u;
		if (!TryGetMonoObjectMember(obj, memberName, out var valueObj) || valueObj == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectUnbox(valueObj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		value = *(uint*)(void*)intPtr;
		return value != 0;
	}

	private unsafe bool TryGetMonoBoundsCenterMember(IntPtr obj, string memberName, out Vector3 center)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		center = Vector3.zero;
		if (!TryGetMonoObjectMember(obj, memberName, out var valueObj) || valueObj == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectUnbox(valueObj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		Bounds val = (Bounds)(*(void*)intPtr);
		Vector3 size = ((Bounds)(ref val)).size;
		if (((Vector3)(ref size)).sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		center = ((Bounds)(ref val)).center;
		return true;
	}

	private bool TryResolveSelfPlayerNetId(out uint selfPlayerNetId)
	{
		selfPlayerNetId = 0u;
		if (TryResolveSelfPlayerNetIdMono(out selfPlayerNetId))
		{
			return selfPlayerNetId != 0;
		}
		Type type = FindLoadedType("XDTDataAndProtocol.PlayerDataCenter", "PlayerDataCenter");
		if (type == null)
		{
			return false;
		}
		MethodInfo method = type.GetMethod("GetSelfNetPlayerId", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (method == null)
		{
			return false;
		}
		try
		{
			object obj = method.Invoke(null, null);
			if (obj is uint)
			{
				selfPlayerNetId = (uint)obj;
				return selfPlayerNetId != 0;
			}
			selfPlayerNetId = Convert.ToUInt32(obj);
			return selfPlayerNetId != 0;
		}
		catch
		{
			return false;
		}
	}

	private unsafe bool TryResolveSelfPlayerNetIdMono(out uint selfPlayerNetId)
	{
		selfPlayerNetId = 0u;
		if (!EnsureAuraMonoApiReady() || !AttachAuraMonoThread() || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTDataAndProtocol", "XDTDataAndProtocol.dll" });
		IntPtr intPtr2 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, "XDTDataAndProtocol", "PlayerDataCenter") : IntPtr.Zero);
		if (intPtr2 == IntPtr.Zero)
		{
			intPtr2 = FindAuraMonoClassAcrossLoadedAssemblies("XDTDataAndProtocol", "PlayerDataCenter");
		}
		if (intPtr2 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr3 = auraMonoClassGetMethodFromName(intPtr2, "GetSelfNetPlayerId", 0);
		if (intPtr3 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr4 = auraMonoRuntimeInvoke(intPtr3, IntPtr.Zero, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr4 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr5 = auraMonoObjectUnbox(intPtr4);
		if (intPtr5 == IntPtr.Zero)
		{
			return false;
		}
		selfPlayerNetId = *(uint*)(void*)intPtr5;
		return selfPlayerNetId != 0;
	}

	private object TryResolveFieldByOwnerId(uint ownerId)
	{
		if (ownerId == 0)
		{
			return null;
		}
		Type type = FindLoadedType("XDTLevelAndEntity.GameplaySystem.HomeLand.HomelandEntitySystem", "HomelandEntitySystem");
		if (type != null)
		{
			MethodInfo method = type.GetMethod("GetPlayerField", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				try
				{
					object obj = method.Invoke(null, new object[1] { ownerId });
					if (obj != null)
					{
						return obj;
					}
				}
				catch
				{
				}
			}
		}
		Type type2 = FindLoadedType("XDTLevelAndEntity.BaseSystem.EntitiesManager.Entities", "Entities");
		if (type2 == null)
		{
			return null;
		}
		object obj3 = null;
		PropertyInfo property = type2.GetProperty("fieldSystem", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null)
		{
			obj3 = property.GetValue(null, null);
		}
		else
		{
			FieldInfo field = type2.GetField("fieldSystem", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				obj3 = field.GetValue(null);
			}
		}
		if (obj3 == null)
		{
			return null;
		}
		MethodInfo methodInfo = obj3.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault(delegate(MethodInfo m)
		{
			if (m.Name != "GetFieldByOwnerId")
			{
				return false;
			}
			ParameterInfo[] parameters = m.GetParameters();
			return parameters.Length == 1 && parameters[0].ParameterType == typeof(uint);
		});
		if (methodInfo == null)
		{
			return null;
		}
		try
		{
			return methodInfo.Invoke(obj3, new object[1] { ownerId });
		}
		catch
		{
			return null;
		}
	}

	private unsafe bool TryResolveCurrentHomeNetIdMono(out uint homeNetId)
	{
		homeNetId = 0u;
		if (!EnsureAuraMonoApiReady() || !AttachAuraMonoThread() || auraMonoClassFromName == null || auraMonoClassGetFieldFromName == null || auraMonoClassVtable == null || auraMonoFieldStaticGetValue == null || auraMonoRootDomain == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTDataAndProtocol", "XDTDataAndProtocol.dll" });
		IntPtr intPtr2 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, "XDTDataAndProtocol", "PlayerDataCenter") : IntPtr.Zero);
		if (intPtr2 == IntPtr.Zero)
		{
			intPtr2 = FindAuraMonoClassAcrossLoadedAssemblies("XDTDataAndProtocol", "PlayerDataCenter");
		}
		if (intPtr2 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr3 = auraMonoClassGetFieldFromName(intPtr2, "homeNetId");
		if (intPtr3 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr4 = auraMonoClassVtable(auraMonoRootDomain, intPtr2);
		if (intPtr4 == IntPtr.Zero)
		{
			return false;
		}
		uint num = 0u;
		auraMonoFieldStaticGetValue(intPtr4, intPtr3, (IntPtr)(&num));
		homeNetId = num;
		return homeNetId != 0;
	}

	private bool TryExtractHomePosition(object fieldComponent, out Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		if (fieldComponent == null)
		{
			return false;
		}
		if (TryGetObjectMember(fieldComponent, "fieldComponent", out var value) && value != null && TryExtractHomePosition(value, out position))
		{
			return true;
		}
		if (TryGetObjectMember(fieldComponent, "Bounds", out var value2) && value2 is Bounds val)
		{
			Vector3 size = ((Bounds)(ref val)).size;
			if (((Vector3)(ref size)).sqrMagnitude > 0.001f)
			{
				position = ((Bounds)(ref val)).center;
				return true;
			}
		}
		Component val2 = (Component)((fieldComponent is Component) ? fieldComponent : null);
		if ((Object)(object)val2 != (Object)null)
		{
			position = val2.transform.position;
			return true;
		}
		if (TryGetObjectMember(fieldComponent, "entity", out var value3))
		{
			if (TryGetObjectMember(value3, "position", out var value4) && value4 is Vector3)
			{
				position = (Vector3)value4;
				return true;
			}
			if (TryGetObjectMember(value3, "transform", out var value5) && TryExtractHomePosition(value5, out position))
			{
				return true;
			}
		}
		return false;
	}

	private bool TryGetUIntMember(object instance, string memberName, out uint value)
	{
		value = 0u;
		if (!TryGetObjectMember(instance, memberName, out var value2))
		{
			return false;
		}
		if (value2 is uint)
		{
			value = (uint)value2;
			return true;
		}
		try
		{
			value = Convert.ToUInt32(value2);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool TryGetObjectMember(object instance, string memberName, out object value)
	{
		value = null;
		if (instance == null)
		{
			return false;
		}
		Type type = instance.GetType();
		PropertyInfo property = type.GetProperty(memberName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null)
		{
			value = property.GetValue(instance, null);
			return true;
		}
		FieldInfo field = type.GetField(memberName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			value = field.GetValue(instance);
			return true;
		}
		return false;
	}

	private string NormalizeNpcTeleportName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return string.Empty;
		}
		return new string(name.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}

	private IEnumerable<string> GetNpcTeleportLookupKeys(string name)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(name))
		{
			return hashSet;
		}
		Action<string> action = delegate(string candidate)
		{
			string text = NormalizeNpcTeleportName(candidate);
			if (!string.IsNullOrEmpty(text))
			{
				hashSet.Add(text);
			}
		};
		action(name);
		int num = name.IndexOf('(');
		if (num > 0)
		{
			action(name.Substring(0, num).Trim());
		}
		action(name.Replace("Mrs.", string.Empty).Replace("Mr.", string.Empty).Trim());
		action(name.Replace("Baily", "Bailey"));
		action(name.Replace("Mrs.Joan", "Joan"));
		action(name.Replace("Massimo (Town)", "Massimo"));
		action(name.Replace("Ka Ching", "Kaching"));
		return hashSet;
	}

	private bool TryResolveNpcTeleportId(string label, Dictionary<string, int> idMap, out int npcId)
	{
		npcId = 0;
		if (idMap == null || idMap.Count == 0)
		{
			return false;
		}
		foreach (string npcTeleportLookupKey in GetNpcTeleportLookupKeys(label))
		{
			if (idMap.TryGetValue(npcTeleportLookupKey, out npcId))
			{
				return true;
			}
		}
		return false;
	}

	private bool TryGetNpcTeleportPosition(object npcComponent, out Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		if (TryGetObjectMember(npcComponent, "position", out var value) && value is Vector3)
		{
			position = (Vector3)value;
			return true;
		}
		if (TryGetObjectMember(npcComponent, "entity", out var value2))
		{
			if (TryGetObjectMember(value2, "position", out var value3) && value3 is Vector3)
			{
				position = (Vector3)value3;
				return true;
			}
			if (TryGetObjectMember(value2, "transform", out var value4) && TryExtractHomePosition(value4, out position))
			{
				return true;
			}
		}
		if (TryGetObjectMember(npcComponent, "transform", out var value5) && TryExtractHomePosition(value5, out position))
		{
			return true;
		}
		return false;
	}

	private void AddOrUpdateNpcTeleportEntry(List<KeyValuePair<string, Vector3>> entries, Dictionary<string, int> indexByName, string rawName, Vector3 position)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(rawName))
		{
			return;
		}
		string text = rawName.Trim();
		string text2 = NormalizeNpcTeleportName(text);
		if (!string.IsNullOrEmpty(text2))
		{
			if (indexByName.TryGetValue(text2, out var value))
			{
				entries[value] = new KeyValuePair<string, Vector3>(entries[value].Key, position);
				return;
			}
			indexByName[text2] = entries.Count;
			entries.Add(new KeyValuePair<string, Vector3>(text, position));
		}
	}

	private Dictionary<string, int> GetNpcTeleportIdMap()
	{
		if (npcTeleportIdCacheReady && cachedNpcTeleportIds != null && cachedNpcTeleportIds.Count > 0)
		{
			LogNpcTeleportDebug("GetNpcTeleportIdMap: using cached ids count=" + cachedNpcTeleportIds.Count);
			return cachedNpcTeleportIds;
		}
		if (npcTeleportIdCacheReady && cachedNpcTeleportIds != null && cachedNpcTeleportIds.Count == 0 && Time.unscaledTime < nextNpcTeleportIdRetryTime)
		{
			LogNpcTeleportDebug("GetNpcTeleportIdMap: using cached empty ids until retry, status=" + npcTeleportIdResolveStatus);
			return cachedNpcTeleportIds;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		Type type = FindLoadedType("TableData", "EcsClient.TableData");
		if (type == null)
		{
			npcTeleportIdResolveStatus = "Managed TableData not found";
			cachedNpcTeleportIds = dictionary;
			npcTeleportIdCacheReady = true;
			nextNpcTeleportIdRetryTime = Time.unscaledTime + 5f;
			return cachedNpcTeleportIds;
		}
		try
		{
			if (type.GetField("TableNpcs", BindingFlags.Static | BindingFlags.Public)?.GetValue(null) is IDictionary dictionary2)
			{
				foreach (DictionaryEntry item in dictionary2)
				{
					int value;
					try
					{
						value = Convert.ToInt32(item.Key);
					}
					catch
					{
						continue;
					}
					object value2 = item.Value;
					if (value2 != null && TryGetObjectMember(value2, "name", out var value3) && value3 is string && !string.IsNullOrWhiteSpace((string)value3))
					{
						string text = NormalizeNpcTeleportName((string)value3);
						if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
						{
							dictionary[text] = value;
						}
					}
				}
			}
		}
		catch
		{
		}
		LogNpcTeleportDebug("Managed NPC id map count=" + dictionary.Count);
		if (dictionary.Count == 0)
		{
			dictionary = BuildNpcTeleportIdMapMono();
		}
		cachedNpcTeleportIds = dictionary;
		npcTeleportIdCacheReady = true;
		nextNpcTeleportIdRetryTime = ((dictionary.Count > 0) ? (Time.unscaledTime + 30f) : (Time.unscaledTime + 5f));
		LogNpcTeleportDebug("Final NPC id map count=" + cachedNpcTeleportIds.Count + " status=" + npcTeleportIdResolveStatus);
		return cachedNpcTeleportIds;
	}

	private unsafe Dictionary<string, int> BuildNpcTeleportIdMapMono()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		npcTeleportIdResolveStatus = "Mono NPC ids unavailable";
		LogNpcTeleportDebug("BuildNpcTeleportIdMapMono: start");
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string key in npcLocations.Keys)
		{
			foreach (string npcTeleportLookupKey in GetNpcTeleportLookupKeys(key))
			{
				hashSet.Add(npcTeleportLookupKey);
			}
		}
		if (!EnsureAuraMonoApiReady() || !AttachAuraMonoThread() || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null)
		{
			npcTeleportIdResolveStatus = "Mono API not ready";
			LogNpcTeleportDebug(npcTeleportIdResolveStatus);
			return dictionary;
		}
		IntPtr intPtr = FindAuraMonoImage(new string[2] { "EcsClient", "EcsClient.dll" });
		if (intPtr == IntPtr.Zero)
		{
			npcTeleportIdResolveStatus = "EcsClient image not found";
			LogNpcTeleportDebug(npcTeleportIdResolveStatus);
			return dictionary;
		}
		LogNpcTeleportDebug("EcsClient image=0x" + intPtr.ToString("X"));
		IntPtr intPtr2 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, string.Empty, "TableData") : IntPtr.Zero);
		if (intPtr2 == IntPtr.Zero && intPtr != IntPtr.Zero)
		{
			intPtr2 = auraMonoClassFromName(intPtr, "EcsClient", "TableData");
		}
		if (intPtr2 == IntPtr.Zero)
		{
			npcTeleportIdResolveStatus = "TableData mono class not found";
			LogNpcTeleportDebug(npcTeleportIdResolveStatus);
			return dictionary;
		}
		LogNpcTeleportDebug("TableData mono class=0x" + intPtr2.ToString("X"));
		IntPtr intPtr3 = auraMonoClassGetMethodFromName(intPtr2, "GetNpc", 2);
		if (intPtr3 == IntPtr.Zero)
		{
			npcTeleportIdResolveStatus = "TableData.GetNpc mono missing";
			LogNpcTeleportDebug(npcTeleportIdResolveStatus);
			return dictionary;
		}
		LogNpcTeleportDebug("TableData.GetNpc mono method=0x" + intPtr3.ToString("X"));
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<string> list = new List<string>();
		for (int i = 1; i <= 200000; i++)
		{
			int value = i;
			bool flag = false;
			IntPtr exc = IntPtr.Zero;
			IntPtr* ptr = stackalloc IntPtr[2];
			*ptr = (IntPtr)(&value);
			ptr[1] = (IntPtr)(&flag);
			IntPtr intPtr4 = auraMonoRuntimeInvoke(intPtr3, IntPtr.Zero, (IntPtr)ptr, ref exc);
			if (exc != IntPtr.Zero || intPtr4 == IntPtr.Zero)
			{
				continue;
			}
			num2++;
			if (!TryGetMonoStringMember(intPtr4, "name", out var value2))
			{
				continue;
			}
			num3++;
			string text = NormalizeNpcTeleportName(value2);
			if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
			{
				dictionary[text] = value;
				num++;
				if (list.Count < 8)
				{
					list.Add(value + ":" + value2);
				}
				hashSet.Remove(text);
				if (hashSet.Count == 0)
				{
					break;
				}
			}
		}
		npcTeleportIdResolveStatus = ((dictionary.Count > 0) ? $"Mono NPC ids: {num} match(es)" : "Mono NPC ids scan returned 0 matches");
		LogNpcTeleportDebug("Mono NPC scan: objects=" + num2 + " names=" + num3 + " matches=" + num + ((list.Count > 0) ? (" samples=" + string.Join(", ", list)) : string.Empty));
		LogNpcTeleportDebug("Mono NPC targets missing=" + hashSet.Count + " status=" + npcTeleportIdResolveStatus);
		return dictionary;
	}

	private void LogNpcTeleportDebug(string message)
	{
		if (!(Time.unscaledTime < nextNpcTeleportDebugLogTime))
		{
			nextNpcTeleportDebugLogTime = Time.unscaledTime + 3f;
			MelonLogger.Msg("[NpcTeleport] " + message);
		}
	}

	private bool TryGetLiveNpcPositionById(int npcId, out Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		if (TryGetLiveNpcPositionByIdMono(npcId, out position))
		{
			return true;
		}
		try
		{
			Type type = FindLoadedType("XDTDataAndProtocol.ProtocolService.MapSpot.MapSpotProtocolManager", "MapSpotProtocolManager");
			Type type2 = FindLoadedType("XDTDataAndProtocol.ProtocolService.MapSpot.SpotEnum", "SpotEnum");
			if (type != null && type2 != null)
			{
				MethodInfo method = type.GetMethod("TryGetMapSpotPosition", BindingFlags.Static | BindingFlags.Public);
				if (method != null)
				{
					object obj = Enum.Parse(type2, "Npc");
					object[] array = new object[3]
					{
						obj,
						npcId,
						Vector3.zero
					};
					object obj2 = method.Invoke(null, array);
					if (obj2 is bool && (bool)obj2 && array[2] is Vector3)
					{
						position = (Vector3)array[2];
						if (position != Vector3.zero)
						{
							return true;
						}
					}
				}
			}
			Type type3 = FindLoadedType("XDTDataAndProtocol.ProtocolService.EcsService", "EcsService");
			Type type4 = FindLoadedType("XDTDataAndProtocol.ProtocolService.MapSpot.IMapSpotQueryService", "IMapSpotQueryService");
			if (type3 == null || type4 == null)
			{
				return false;
			}
			MethodInfo methodInfo = type3.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "TryGet" && m.IsGenericMethodDefinition && m.GetParameters().Length == 2);
			if (methodInfo == null)
			{
				return false;
			}
			object[] array2 = new object[2] { null, false };
			object obj3 = methodInfo.MakeGenericMethod(type4).Invoke(null, array2);
			if (!(obj3 is bool) || !(bool)obj3 || array2[0] == null)
			{
				return false;
			}
			object obj4 = array2[0];
			MethodInfo method2 = obj4.GetType().GetMethod("TryGetNetIdByNpcId", BindingFlags.Instance | BindingFlags.Public);
			MethodInfo method3 = obj4.GetType().GetMethod("TryGetSpotPosition", BindingFlags.Instance | BindingFlags.Public);
			if (method2 == null || method3 == null)
			{
				return false;
			}
			object[] array3 = new object[2] { npcId, 0u };
			object obj5 = method2.Invoke(obj4, array3);
			if (!(obj5 is bool) || !(bool)obj5)
			{
				return false;
			}
			uint num;
			try
			{
				num = Convert.ToUInt32(array3[1]);
			}
			catch
			{
				return false;
			}
			if (num == 0)
			{
				return false;
			}
			object[] array4 = new object[2]
			{
				num,
				Vector3.zero
			};
			object obj7 = method3.Invoke(obj4, array4);
			if (!(obj7 is bool) || !(bool)obj7 || !(array4[1] is Vector3))
			{
				return false;
			}
			position = (Vector3)array4[1];
			return position != Vector3.zero;
		}
		catch
		{
			return false;
		}
	}

	private unsafe bool TryGetLiveNpcPositionByIdMono(int npcId, out Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		if (npcId <= 0 || !EnsureAuraMonoApiReady() || !AttachAuraMonoThread() || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTDataAndProtocol", "XDTDataAndProtocol.dll" });
		IntPtr intPtr2 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, "XDTDataAndProtocol.ProtocolService.MapSpot", "MapSpotProtocolManager") : IntPtr.Zero);
		if (intPtr2 == IntPtr.Zero)
		{
			intPtr2 = FindAuraMonoClassAcrossLoadedAssemblies("XDTDataAndProtocol.ProtocolService.MapSpot", "MapSpotProtocolManager");
		}
		if (intPtr2 == IntPtr.Zero)
		{
			return false;
		}
		IntPtr intPtr3 = auraMonoClassGetMethodFromName(intPtr2, "TryGetMapSpotPosition", 3);
		if (intPtr3 == IntPtr.Zero)
		{
			return false;
		}
		int num = 2;
		Vector3 zero = Vector3.zero;
		IntPtr exc = IntPtr.Zero;
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (IntPtr)(&num);
		ptr[1] = (IntPtr)(&npcId);
		ptr[2] = (IntPtr)(&zero);
		IntPtr intPtr4 = auraMonoRuntimeInvoke(intPtr3, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero || intPtr4 == IntPtr.Zero || !TryUnboxMonoBoolean(intPtr4, out var value) || !value)
		{
			return false;
		}
		position = zero;
		return position != Vector3.zero;
	}

	private bool TryGetMonoStringMember(IntPtr obj, string memberName, out string value)
	{
		value = string.Empty;
		if (TryGetMonoObjectMember(obj, memberName, out var valueObj))
		{
			return TryReadMonoString(valueObj, out value);
		}
		return false;
	}

	private bool TryReadMonoString(IntPtr monoStringObj, out string value)
	{
		value = string.Empty;
		if (monoStringObj == IntPtr.Zero || auraMonoStringToUtf8 == null)
		{
			return false;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = auraMonoStringToUtf8(monoStringObj);
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			value = Marshal.PtrToStringAnsi(intPtr) ?? string.Empty;
			return !string.IsNullOrWhiteSpace(value);
		}
		catch
		{
			value = string.Empty;
			return false;
		}
		finally
		{
			if (intPtr != IntPtr.Zero && auraMonoFree != null)
			{
				try
				{
					auraMonoFree(intPtr);
				}
				catch
				{
				}
			}
		}
	}

	private int PopulateLiveNpcEntriesFromMapSpots(List<KeyValuePair<string, Vector3>> entries, Dictionary<string, int> indexByName, Dictionary<string, int> npcIdMap)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		try
		{
			Type type = FindLoadedType("XDTGameSystem.GameplaySystem.MapSpots.MapSpotsSystem", "MapSpotsSystem");
			if (type == null)
			{
				return 0;
			}
			object obj = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)?.GetValue(null, null);
			if (obj == null)
			{
				FieldInfo field = type.GetField("Instance", BindingFlags.Static | BindingFlags.Public);
				if (field != null)
				{
					obj = field.GetValue(null);
				}
			}
			if (obj == null)
			{
				return 0;
			}
			MethodInfo method = obj.GetType().GetMethod("GetMapSpots", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
			if (method == null)
			{
				return 0;
			}
			if (!(method.Invoke(obj, null) is IEnumerable enumerable))
			{
				return 0;
			}
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (KeyValuePair<string, Vector3> npcLocation in npcLocations)
			{
				if (TryResolveNpcTeleportId(npcLocation.Key, npcIdMap, out var npcId) && !dictionary.ContainsKey(npcId))
				{
					dictionary[npcId] = npcLocation.Key;
				}
			}
			foreach (object item in enumerable)
			{
				if (item != null && TryGetObjectMember(item, "category", out var value) && value != null && string.Equals(value.ToString(), "Npc", StringComparison.OrdinalIgnoreCase) && TryGetObjectMember(item, "usageId", out var value2) && TryGetObjectMember(item, "position", out var value3) && value3 is Vector3)
				{
					int key;
					try
					{
						key = Convert.ToInt32(value2);
					}
					catch
					{
						continue;
					}
					if (dictionary.TryGetValue(key, out var value4))
					{
						AddOrUpdateNpcTeleportEntry(entries, indexByName, value4, (Vector3)value3);
						num++;
					}
				}
			}
		}
		catch
		{
		}
		return num;
	}

	private List<KeyValuePair<string, Vector3>> GetTeleportNpcEntries()
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)GetPlayer() == (Object)null)
		{
			npcTeleportStatus = "Not Ready";
			cachedNpcTeleportEntries = new List<KeyValuePair<string, Vector3>>();
			nextNpcTeleportRefreshTime = Time.unscaledTime + 0.5f;
			LogNpcTeleportDebug("GetTeleportNpcEntries: player not ready");
			return cachedNpcTeleportEntries;
		}
		if (cachedNpcTeleportEntries != null && Time.unscaledTime < nextNpcTeleportRefreshTime)
		{
			LogNpcTeleportDebug("GetTeleportNpcEntries: using cached entries count=" + cachedNpcTeleportEntries.Count + " status=" + npcTeleportStatus);
			return cachedNpcTeleportEntries;
		}
		List<KeyValuePair<string, Vector3>> list = new List<KeyValuePair<string, Vector3>>();
		Dictionary<string, int> indexByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, int> npcTeleportIdMap = GetNpcTeleportIdMap();
		LogNpcTeleportDebug("GetTeleportNpcEntries: idMapCount=" + npcTeleportIdMap.Count + " cacheReady=" + npcTeleportIdCacheReady + " resolveStatus=" + npcTeleportIdResolveStatus);
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, Vector3> npcLocation in npcLocations)
		{
			if (TryResolveNpcTeleportId(npcLocation.Key, npcTeleportIdMap, out var npcId))
			{
				num2++;
				if (TryGetLiveNpcPositionById(npcId, out var position))
				{
					AddOrUpdateNpcTeleportEntry(list, indexByName, npcLocation.Key, position);
					num++;
				}
			}
		}
		cachedNpcTeleportEntries = list;
		nextNpcTeleportRefreshTime = Time.unscaledTime + ((showMenu && selectedTab == 5 && teleportSubTab == 2) ? 2.5f : 10f);
		npcTeleportStatus = ((num > 0) ? $"Live NPCs: {num}/{npcLocations.Count}" : ((num2 > 0) ? "No live NPC locations found" : ("No NPC ids resolved" + (string.IsNullOrEmpty(npcTeleportIdResolveStatus) ? string.Empty : (" [" + npcTeleportIdResolveStatus + "]")))));
		LogNpcTeleportDebug("GetTeleportNpcEntries: built entries count=" + list.Count + " matchedIds=" + num2 + " liveMatches=" + num + " status=" + npcTeleportStatus);
		return cachedNpcTeleportEntries;
	}

	private Type FindLoadedType(params string[] names)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		string[] array = names;
		Assembly[] array2;
		foreach (string text in array)
		{
			Type type = Type.GetType(text, throwOnError: false);
			if (type != null)
			{
				return type;
			}
			array2 = assemblies;
			for (int j = 0; j < array2.Length; j++)
			{
				Type type2 = array2[j].GetType(text, throwOnError: false);
				if (type2 != null)
				{
					return type2;
				}
			}
		}
		array2 = assemblies;
		foreach (Assembly assembly in array2)
		{
			Type[] types;
			try
			{
				types = assembly.GetTypes();
			}
			catch
			{
				continue;
			}
			Type[] array3 = types;
			foreach (Type type3 in array3)
			{
				if (type3 == null)
				{
					continue;
				}
				array = names;
				foreach (string b in array)
				{
					if (string.Equals(type3.FullName, b, StringComparison.Ordinal) || string.Equals(type3.Name, b, StringComparison.Ordinal))
					{
						return type3;
					}
				}
			}
		}
		return null;
	}

	private void TeleportToLocation(Vector3 targetPos)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Msg("Player not found!");
			return;
		}
		_ = val.transform.position;
		OverridePosition = targetPos;
		OverridePlayerPosition = true;
		CharacterController component = val.GetComponent<CharacterController>();
		if ((Object)(object)component != (Object)null)
		{
			((Collider)component).enabled = false;
		}
		val.transform.position = targetPos;
		if ((Object)(object)component != (Object)null)
		{
			((Collider)component).enabled = true;
		}
		teleportFramesRemaining = 30;
	}

	private void TeleportToLocation(Vector3 targetPos, Quaternion targetRot)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Msg("Player not found!");
			return;
		}
		_ = val.transform.position;
		OverridePosition = targetPos;
		OverridePlayerPosition = true;
		PlayerOverrideRot = targetRot;
		OverridePlayerRotation = true;
		CharacterController component = val.GetComponent<CharacterController>();
		if ((Object)(object)component != (Object)null)
		{
			((Collider)component).enabled = false;
		}
		val.transform.position = targetPos;
		val.transform.rotation = targetRot;
		if ((Object)(object)component != (Object)null)
		{
			((Collider)component).enabled = true;
		}
		teleportFramesRemaining = 30;
		playerRotationFramesRemaining = 30;
	}

	private void InspectPlayerComponents()
	{
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Msg("Player not found!");
			return;
		}
		MelonLogger.Msg("=== PLAYER COMPONENTS (Il2Cpp) ===");
		Component[] array = Il2CppArrayBase<Component>.op_Implicit(val.GetComponents<Component>());
		foreach (Component val2 in array)
		{
			if ((Object)(object)val2 == (Object)null)
			{
				continue;
			}
			try
			{
				string fullName = ((object)val2).GetType().FullName;
				MelonLogger.Msg("GetType().FullName: " + fullName);
				Type il2CppType = ((Object)val2).GetIl2CppType();
				if (il2CppType != (Type)null)
				{
					MelonLogger.Msg("Il2CppType.Name: " + ((MemberInfo)il2CppType).Name);
					MelonLogger.Msg("Il2CppType.FullName: " + il2CppType.FullName);
				}
				Type baseType = ((object)val2).GetType().BaseType;
				if (baseType != null)
				{
					MelonLogger.Msg("BaseType: " + baseType.FullName);
				}
				MelonLogger.Msg("comp.name: " + ((Object)val2).name);
				MelonLogger.Msg("---");
			}
			catch (Exception ex)
			{
				MelonLogger.Msg("Error inspecting component: " + ex.Message);
			}
		}
		MelonLogger.Msg("=== END ===");
	}

	private void StartPatrol()
	{
		if (patrolPoints.Count != 0)
		{
			isPatrolActive = true;
			patrolCoroutine = MelonCoroutines.Start(PatrolRoutine());
		}
	}

	private IEnumerator PatrolRoutine()
	{
		int index = 0;
		while (isPatrolActive && patrolPoints.Count != 0)
		{
			TeleportTo(patrolPoints[index]);
			yield return (object)new WaitForSeconds(waitAtSpot);
			for (int i = 0; i < 15; i++)
			{
				RunSpamClicker();
				yield return (object)new WaitForSeconds(0.12f);
			}
			ForceCloseMenuIfOpen();
			index++;
			if (index >= patrolPoints.Count)
			{
				index = 0;
			}
		}
		isPatrolActive = false;
	}

	private IEnumerator CookingPatrolRoutine()
	{
		int index = 0;
		while (isCookingPatrolActive && cookingPatrolEnabled && cookingPatrolPoints.Count != 0)
		{
			CookingPatrolPoint cookingPatrolPoint = cookingPatrolPoints[index];
			TeleportTo(cookingPatrolPoint.Position.ToVector3());
			Quaternion playerOverrideRot = cookingPatrolPoint.Rotation.ToQuaternion();
			OverridePlayerRotation = true;
			PlayerOverrideRot = playerOverrideRot;
			playerRotationFramesRemaining = 100;
			yield return (object)new WaitForSecondsRealtime(cookingWaitAtSpot);
			OverridePlayerRotation = false;
			playerRotationFramesRemaining = 0;
			index++;
			if (index >= cookingPatrolPoints.Count)
			{
				index = 0;
			}
		}
		isCookingPatrolActive = false;
		OverridePlayerRotation = false;
	}

	private void RunSpamClicker()
	{
		string[] array = workPaths;
		foreach (string path in array)
		{
			ClickButtonIfExists(path);
		}
		ClickCookingCleanupThrottled(0.45f);
	}

	private void ForceCloseMenuIfOpen()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/CookPanel(Clone)");
			if (!((Object)(object)val != (Object)null) || !val.activeInHierarchy)
			{
				return;
			}
			bool flag = false;
			Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
			if (array != null)
			{
				Button[] array2 = array;
				foreach (Button val2 in array2)
				{
					if ((Object)(object)val2 == (Object)null)
					{
						continue;
					}
					try
					{
						string text = ((Object)val2).name.ToLower();
						if ((text.Contains("close") || text.Contains("back") || text.Contains("exit") || text.Contains("return")) && ((Selectable)val2).interactable)
						{
							((UnityEvent)val2.onClick).Invoke();
							flag = true;
							break;
						}
					}
					catch
					{
					}
				}
			}
			if (!flag)
			{
				SendEscMessage();
			}
		}
		catch
		{
		}
	}

	private void SendEscMessage()
	{
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != IntPtr.Zero)
			{
				PostMessage(foregroundWindow, 256u, (IntPtr)27, IntPtr.Zero);
				PostMessage(foregroundWindow, 257u, (IntPtr)27, IntPtr.Zero);
			}
		}
		catch
		{
		}
	}

	private void SendEnterMessage()
	{
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != IntPtr.Zero)
			{
				PostMessage(foregroundWindow, 256u, (IntPtr)13, IntPtr.Zero);
				PostMessage(foregroundWindow, 257u, (IntPtr)13, IntPtr.Zero);
			}
		}
		catch
		{
		}
	}

	private void SendFMessage()
	{
		try
		{
			SimulateFKeyPulse();
			return;
		}
		catch
		{
		}
		try
		{
			INPUT[] array = new INPUT[2];
			array[0].type = 1;
			array[0].u.ki.wVk = 70;
			array[0].u.ki.dwFlags = 0u;
			array[1].type = 1;
			array[1].u.ki.wVk = 70;
			array[1].u.ki.dwFlags = 2u;
			SendInput(2u, array, Marshal.SizeOf(typeof(INPUT)));
		}
		catch
		{
		}
	}

	private void SimulateFKeyPulse(float holdSeconds = 0.12f)
	{
		try
		{
			SimulateFKeyDown = true;
			SimulateFKeyHeld = true;
			SimulateFKeyUp = false;
			nextSimulatedFKeyClearAt = Time.unscaledTime + Mathf.Max(0.02f, holdSeconds);
		}
		catch
		{
		}
	}

	private void DirectClickInteractButton()
	{
		try
		{
			try
			{
				IntPtr intPtr = Process.GetCurrentProcess().MainWindowHandle;
				if (intPtr == IntPtr.Zero)
				{
					intPtr = FindWindow("UnityWndClass", null);
				}
				if (intPtr != IntPtr.Zero)
				{
					IntPtr lParam = new IntPtr(2162689);
					IntPtr lParam2 = new IntPtr(-1071579135);
					PostMessage(intPtr, 256u, new IntPtr(70), lParam);
					PostMessage(intPtr, 257u, new IntPtr(70), lParam2);
				}
			}
			catch
			{
			}
			string[] array = new string[8] { "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w/Joy@ani/stick@frame/normal", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/middle_right_layout@go/skill_bar@w@go/skill_bar@go/main_joy@go@w", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_chop@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_mine@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/quick_action@btn", "GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_harvest@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn" };
			for (int i = 0; i < array.Length; i++)
			{
				GameObject val = GameObject.Find(array[i]);
				if ((Object)(object)val != (Object)null && val.activeInHierarchy)
				{
					DirectClickGameButton(val);
				}
			}
		}
		catch
		{
		}
	}

	private void DirectClickGameButton(GameObject buttonObj)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			RectTransform component = buttonObj.GetComponent<RectTransform>();
			Vector2 zero = Vector2.zero;
			if ((Object)(object)component != (Object)null)
			{
				Vector3 position = ((Transform)component).position;
				((Vector2)(ref zero))._002Ector(position.x, position.y);
			}
			PointerEventData val = new PointerEventData(EventSystem.current);
			val.button = (InputButton)0;
			val.position = zero;
			val.pressPosition = zero;
			val.pointerPress = buttonObj;
			val.rawPointerPress = buttonObj;
			val.pointerEnter = buttonObj;
			val.clickCount = 1;
			val.eligibleForClick = true;
			ExecuteEvents.Execute<IPointerEnterHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerEnterHandler);
			ExecuteEvents.Execute<IPointerDownHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute<IPointerUpHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
			ExecuteEvents.Execute<IPointerClickHandler>(buttonObj, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
			Button component2 = buttonObj.GetComponent<Button>();
			if ((Object)(object)component2 != (Object)null && ((Selectable)component2).interactable)
			{
				try
				{
					((UnityEvent)component2.onClick).Invoke();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void SendLeftClickMessage()
	{
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			if (foregroundWindow != IntPtr.Zero)
			{
				PostMessage(foregroundWindow, 513u, (IntPtr)1, IntPtr.Zero);
				PostMessage(foregroundWindow, 514u, IntPtr.Zero, IntPtr.Zero);
			}
		}
		catch
		{
		}
	}

	private void SendLeftClickInputTap()
	{
		try
		{
			mouse_event(2u, 0u, 0u, 0u, UIntPtr.Zero);
			mouse_event(4u, 0u, 0u, 0u, UIntPtr.Zero);
		}
		catch
		{
			SendLeftClickMessage();
		}
	}

	private void RunAntiAfkTick()
	{
		if (antiAfkEnabled && !showMenu && !(Time.unscaledTime - lastAntiAfkPulseAt < Mathf.Max(5f, antiAfkInterval)))
		{
			lastAntiAfkPulseAt = Time.unscaledTime;
			AutoFishLogic.SimulateMouseButton0Down = true;
			AutoFishLogic.SimulateMouseButton0 = true;
			antiAfkMouseDownClearAt = Time.unscaledTime + 0.05f;
			antiAfkMouseHoldClearAt = Time.unscaledTime + 0.12f;
		}
	}

	public static GameObject GetLocalPlayer()
	{
		try
		{
			if ((Object)(object)cachedLocalPlayer != (Object)null && cachedLocalPlayer.activeInHierarchy)
			{
				return cachedLocalPlayer;
			}
		}
		catch
		{
			cachedLocalPlayer = null;
		}
		if (Time.unscaledTime - lastLocalPlayerCheckTime < 1f && (Object)(object)cachedLocalPlayer != (Object)null)
		{
			return cachedLocalPlayer;
		}
		lastLocalPlayerCheckTime = Time.unscaledTime;
		try
		{
			GameObject[] array = Il2CppArrayBase<GameObject>.op_Implicit(Object.FindObjectsOfType<GameObject>());
			foreach (GameObject val in array)
			{
				if (!((Object)(object)val == (Object)null) && ((Object)val).name != null && ((Object)val).name.Contains("p_player_skeleton") && (Object)(object)val.GetComponentInChildren<Camera>() != (Object)null)
				{
					cachedLocalPlayer = val;
					return cachedLocalPlayer;
				}
			}
		}
		catch
		{
		}
		cachedLocalPlayer = GameObject.Find("p_player_skeleton(Clone)");
		return cachedLocalPlayer;
	}

	private GameObject GetPlayer()
	{
		return GetLocalPlayer();
	}

	private GameObject FindPlayerRoot()
	{
		try
		{
			GameObject player = GetPlayer();
			if ((Object)(object)player == (Object)null)
			{
				return null;
			}
			if ((Object)(object)player.transform == (Object)null)
			{
				return player;
			}
			Transform root = player.transform.root;
			if ((Object)(object)root != (Object)null && (Object)(object)((Component)root).gameObject != (Object)null)
			{
				return ((Component)root).gameObject;
			}
			return player;
		}
		catch
		{
			return GetPlayer();
		}
	}

	private void TeleportTo(Vector3 targetPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		OverridePosition = targetPos;
		OverridePlayerPosition = true;
		teleportFramesRemaining = 10;
		GameObject player = GetPlayer();
		if ((Object)(object)player != (Object)null)
		{
			player.transform.position = targetPos;
			if ((Object)(object)player.transform.root != (Object)null)
			{
				player.transform.root.position = targetPos;
			}
		}
	}

	private void SyncTeleportPosition()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!OverridePlayerPosition || teleportFramesRemaining <= 0)
		{
			return;
		}
		teleportFramesRemaining--;
		GameObject player = GetPlayer();
		if ((Object)(object)player != (Object)null)
		{
			player.transform.position = OverridePosition;
			if ((Object)(object)player.transform.root != (Object)null)
			{
				player.transform.root.position = OverridePosition;
			}
		}
		if (teleportFramesRemaining > 0)
		{
			return;
		}
		OverridePlayerPosition = false;
		try
		{
			if (isResourceFarmTeleport)
			{
				OnTeleportArrivedResource();
			}
		}
		catch
		{
		}
	}

	private void RunAutoSnowLogic()
	{
		float unscaledTime = Time.unscaledTime;
		if (snowWidgetQueue.Count > 0)
		{
			if (unscaledTime - lastSnowClickTime >= snowClickInterval)
			{
				lastSnowClickTime = unscaledTime;
				GameObject val = snowWidgetQueue.Dequeue();
				if ((Object)(object)val != (Object)null && val.activeInHierarchy)
				{
					DirectClickSnowWidget(val);
					snowClickCount++;
				}
			}
		}
		else
		{
			if (unscaledTime - lastSnowClickTime < snowClickInterval)
			{
				return;
			}
			lastSnowClickTime = unscaledTime;
			try
			{
				GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/SnowSculpturePanel(Clone)");
				if ((Object)(object)val2 == (Object)null || !val2.activeInHierarchy)
				{
					return;
				}
				Transform[] array = Il2CppArrayBase<Transform>.op_Implicit(val2.GetComponentsInChildren<Transform>(true));
				foreach (Transform val3 in array)
				{
					if (!((Object)val3).name.Contains("SnowSculptureButtonWidget") || !((Component)val3).gameObject.activeInHierarchy)
					{
						continue;
					}
					Transform val4 = val3.Find("AniRoot@queuegroup");
					if ((Object)(object)val4 == (Object)null)
					{
						continue;
					}
					Transform val5 = val4.Find("Button");
					if (!((Object)(object)val5 == (Object)null) && ((Component)val5).gameObject.activeInHierarchy)
					{
						Transform val6 = val5.Find("Light@go");
						Transform val7 = val5.Find("Correct@go");
						bool num = (Object)(object)val6 != (Object)null && ((Component)val6).gameObject.activeInHierarchy;
						bool flag = (Object)(object)val7 != (Object)null && ((Component)val7).gameObject.activeInHierarchy;
						if (num && !flag)
						{
							snowWidgetQueue.Enqueue(((Component)val3).gameObject);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Msg("[AutoSnow] Error: " + ex.Message);
			}
		}
	}

	private void DirectClickSnowWidget(GameObject widgetObj)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			RectTransform component = widgetObj.GetComponent<RectTransform>();
			Vector2 zero = Vector2.zero;
			if ((Object)(object)component != (Object)null)
			{
				Vector3 position = ((Transform)component).position;
				((Vector2)(ref zero))._002Ector(position.x, position.y);
			}
			PointerEventData val = new PointerEventData(EventSystem.current);
			val.button = (InputButton)0;
			val.position = zero;
			val.pressPosition = zero;
			val.pointerPress = widgetObj;
			val.rawPointerPress = widgetObj;
			val.pointerEnter = widgetObj;
			val.clickCount = 1;
			val.eligibleForClick = true;
			GraphicRaycaster componentInParent = widgetObj.GetComponentInParent<GraphicRaycaster>();
			val.pointerCurrentRaycast = new RaycastResult
			{
				gameObject = widgetObj,
				module = (BaseRaycaster)(object)componentInParent,
				screenPosition = zero
			};
			val.pointerPressRaycast = val.pointerCurrentRaycast;
			ExecuteEvents.Execute<IPointerEnterHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerEnterHandler);
			ExecuteEvents.Execute<IPointerDownHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute<IPointerUpHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler);
			ExecuteEvents.Execute<IPointerClickHandler>(widgetObj, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AutoSnow] Widget click error: " + ex.Message);
		}
	}

	private void RunSculptIconRapid()
	{
		try
		{
			float unscaledTime = Time.unscaledTime;
			if (!(unscaledTime - lastSculptIconClickTime < sculptIconClickInterval))
			{
				lastSculptIconClickTime = unscaledTime;
				GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list/CommonIconForInteract(Clone)/root_visible@go/icon@img@btn");
				if (!((Object)(object)val == (Object)null) && val.activeInHierarchy)
				{
					DirectClickSnowWidget(val);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[SculptRapid] Error: " + ex.Message);
		}
	}

	private void StartAutoBuy()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GameObject val = GameObject.Find("p_player_skeleton(Clone)");
			if ((Object)(object)val != (Object)null)
			{
				autoBuySavedPosition = val.transform.position;
			}
			autoBuySubState = 1;
			autoBuyStepTimer = Time.unscaledTime + 0.1f;
			autoBuyShopWaitStartedAt = 0f;
			autoBuyStoreSelectRetryCount = 0;
			autoBuyPreviousGameSpeed = gameSpeed;
			gameSpeed = 5f;
			autoBuyForcedGameSpeed = true;
			autoBuyCurrentIngredientIndex = 0;
			autoBuyPurchasedCount = 0;
			autoBuyShopScrollStep = -1;
			autoBuyPopupCloseRetryAt = 0f;
			autoBuyPopupSlowScanAt = 0f;
			TeleportToLocation(autoBuyNearbyPos);
			MelonLogger.Msg("[AutoBuy] Started: teleporting to nearby position first (Game Speed x5.0)");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AutoBuy] Start error: " + ex.Message);
			StopAutoBuy("Start error");
		}
	}

	private void StopAutoBuy(string reason)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		MelonLogger.Msg("[AutoBuy] Stopped: " + reason);
		CloseAutoBuyPanels();
		autoBuyEnabled = false;
		autoBuySubState = 0;
		autoBuyShopScrollStep = -1;
		autoBuyPopupCloseRetryAt = 0f;
		autoBuyPopupSlowScanAt = 0f;
		if (autoBuyForcedGameSpeed)
		{
			gameSpeed = Mathf.Max(1f, autoBuyPreviousGameSpeed);
			autoBuyForcedGameSpeed = false;
		}
		try
		{
			EventSystem current = EventSystem.current;
			EventSystem val = (((Object)(object)blockedEventSystem != (Object)null) ? blockedEventSystem : current);
			if ((Object)(object)val != (Object)null)
			{
				((Behaviour)val).enabled = true;
			}
			eventSystemBlockedByMenu = false;
			blockedEventSystem = null;
			if ((Object)(object)current != (Object)null)
			{
				current.SetSelectedGameObject((GameObject)null);
				current.sendNavigationEvents = true;
			}
		}
		catch
		{
		}
		if (autoBuySavedPosition != Vector3.zero)
		{
			TeleportToLocation(autoBuySavedPosition);
			autoBuySavedPosition = Vector3.zero;
		}
	}

	private void CloseAutoBuyPanels()
	{
		try
		{
			TryCloseAutoBuyObtainedPopup();
			string[] array = new string[1] { "GameApp/startup_root(Clone)/XDRUIRoot/Tip/TipPanel(Clone)/AlertRewardPanel(Clone)" };
			for (int i = 0; i < array.Length; i++)
			{
				GameObject val = GameObject.Find(array[i]);
				if ((Object)(object)val != (Object)null && val.activeInHierarchy)
				{
					SimulateClick(val);
				}
			}
			ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/back@btn");
			ClickButtonIfExists("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/exit@btn@go");
			string[] array2 = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/main@go/DialogMsgWidget@go@w/content@go/text@list@t/Viewport/textContent@t/DialogueTextWidget(Clone)/content@txt", "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/main@go/DialogMsgWidget@go@w/content@go/bg", "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/main@go/DialogMsgWidget@go@w/content@go", "GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)/AniRoot@go@ani/main@go/DialogMsgWidget@go@w" };
			for (int j = 0; j < array2.Length; j++)
			{
				GameObject val2 = GameObject.Find(array2[j]);
				if ((Object)(object)val2 != (Object)null && val2.activeInHierarchy)
				{
					SimulateClick(val2);
				}
			}
			TryAdvanceDialogueText();
			string[] array3 = new string[2] { "GameApp/startup_root(Clone)/XDUIRoot/Top/SalePanel(Clone)", "GameApp/startup_root(Clone)/XDUIRoot/Full/ShopPanel(Clone)" };
			for (int k = 0; k < array3.Length; k++)
			{
				GameObject val3 = GameObject.Find(array3[k]);
				if ((Object)(object)val3 == (Object)null || !val3.activeInHierarchy)
				{
					continue;
				}
				Button[] array4 = Il2CppArrayBase<Button>.op_Implicit(val3.GetComponentsInChildren<Button>(true));
				foreach (Button val4 in array4)
				{
					if (!((Object)(object)val4 == (Object)null) && ((Selectable)val4).interactable && ((Component)val4).gameObject.activeInHierarchy)
					{
						string text = (((Object)val4).name ?? string.Empty).ToLowerInvariant();
						if (text.Contains("close") || text.Contains("back") || text.Contains("return") || text.Contains("exit") || text.Contains("cancel"))
						{
							((UnityEvent)val4.onClick).Invoke();
							break;
						}
					}
				}
			}
		}
		catch
		{
		}
	}

	private bool TryCloseAutoBuyObtainedPopup()
	{
		try
		{
			if (TryCloseAlertRewardPopupViaTipManager())
			{
				MelonLogger.Msg("[AutoBuy] Closed obtained popup via TipManager");
				return true;
			}
			string text = "GameApp/startup_root(Clone)/XDRUIRoot/Tip/TipPanel(Clone)/AlertRewardPanel(Clone)";
			GameObject val = GameObject.Find(text);
			if (TryInvokeAlertRewardPanelConfirm(val))
			{
				MelonLogger.Msg("[AutoBuy] Closed obtained popup via AlertRewardPanel confirm logic");
				return true;
			}
			string path = text + "/AniRoot@ani/mask/operatorsframe/confirm@btn";
			if (ClickButtonIfExistsReturn(path))
			{
				MelonLogger.Msg("[AutoBuy] Closed obtained popup via confirm button");
				return true;
			}
			string[] array = new string[3]
			{
				text + "/AniRoot@ani/popup/background",
				text + "/AniRoot@ani/mask",
				text + "/AniRoot@ani/popup/content/rewards@list/Viewport/Content/RewardWidget(Clone)/cell@btn"
			};
			for (int i = 0; i < array.Length; i++)
			{
				GameObject val2 = GameObject.Find(array[i]);
				if ((Object)(object)val2 != (Object)null && val2.activeInHierarchy && (DirectClickGameButtonReturn(val2) || SimulateClick(val2)))
				{
					MelonLogger.Msg("[AutoBuy] Closed obtained popup");
					return true;
				}
			}
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				if (DirectClickGameButtonReturn(val) || SimulateClick(val))
				{
					MelonLogger.Msg("[AutoBuy] Closed obtained popup via panel root");
					return true;
				}
				SendLeftClickInputTap();
				SendEnterMessage();
				SendEscMessage();
				return true;
			}
			if (Time.unscaledTime >= autoBuyPopupSlowScanAt)
			{
				autoBuyPopupSlowScanAt = Time.unscaledTime + 1f;
				Transform[] array2 = Il2CppArrayBase<Transform>.op_Implicit(Object.FindObjectsOfType<Transform>());
				foreach (Transform val3 in array2)
				{
					if (!((Object)(object)val3 == (Object)null) && (((Object)val3).name ?? string.Empty).Equals("AlertRewardPanel(Clone)", StringComparison.OrdinalIgnoreCase))
					{
						GameObject gameObject = ((Component)val3).gameObject;
						if (!((Object)(object)gameObject == (Object)null) && gameObject.activeInHierarchy && (DirectClickGameButtonReturn(gameObject) || SimulateClick(gameObject)))
						{
							MelonLogger.Msg("[AutoBuy] Closed obtained popup via slow scan");
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool TryCloseAlertRewardPopupViaTipManager()
	{
		try
		{
			if (TryCloseAlertRewardPopupViaTipManagerMono())
			{
				return true;
			}
			if (!tipManagerReflectionInitialized)
			{
				tipManagerReflectionInitialized = true;
				cachedTipManagerType = FindLoadedType("XDTGame.UI.Panel.Tip.TipManager", "TipManager");
				cachedAlertRewardPanelType = FindLoadedType("XDTGame.UI.Panel.AlertRewardPanel", "AlertRewardPanel");
				if (cachedTipManagerType != null)
				{
					cachedTipInstanceProp = cachedTipManagerType.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
					cachedGetTipByTypeMethod = cachedTipManagerType.GetMethod("GetTip", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(Type) }, null);
					cachedTipPanelField = cachedTipManagerType.GetField("_tipPanel", BindingFlags.Instance | BindingFlags.NonPublic);
					if (cachedAlertRewardPanelType != null)
					{
						MethodInfo[] methods = cachedTipManagerType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
						foreach (MethodInfo methodInfo in methods)
						{
							if (methodInfo.Name == "GetTip" && methodInfo.IsGenericMethodDefinition && methodInfo.GetParameters().Length == 0)
							{
								cachedGetTipGenericMethod = methodInfo.MakeGenericMethod(cachedAlertRewardPanelType);
							}
							else if (methodInfo.Name == "CloseTip" && methodInfo.IsGenericMethodDefinition && methodInfo.GetParameters().Length == 0)
							{
								cachedCloseTipGenericMethod = methodInfo.MakeGenericMethod(cachedAlertRewardPanelType);
							}
						}
						cachedAlertPanelClearMethod = cachedAlertRewardPanelType.GetMethod("Clear", BindingFlags.Instance | BindingFlags.Public);
					}
				}
			}
			Type type = cachedTipManagerType;
			Type type2 = cachedAlertRewardPanelType;
			if (type == null || type2 == null)
			{
				return false;
			}
			PropertyInfo propertyInfo = cachedTipInstanceProp;
			object obj = ((propertyInfo != null) ? propertyInfo.GetValue(null, null) : null);
			if (obj == null)
			{
				return false;
			}
			MethodInfo methodInfo2 = cachedGetTipByTypeMethod;
			object obj2 = ((methodInfo2 != null) ? methodInfo2.Invoke(obj, new object[1] { type2 }) : null);
			if (obj2 != null)
			{
				MethodInfo method = obj2.GetType().GetMethod("Close", BindingFlags.Instance | BindingFlags.NonPublic);
				if (method != null && method.IsGenericMethodDefinition)
				{
					method.MakeGenericMethod(type2).Invoke(obj2, null);
					return true;
				}
			}
			MethodInfo methodInfo3 = cachedGetTipGenericMethod;
			MethodInfo methodInfo4 = cachedCloseTipGenericMethod;
			if (methodInfo3 != null)
			{
				object obj3 = methodInfo3.Invoke(obj, null);
				if (obj3 != null)
				{
					MethodInfo methodInfo5 = cachedAlertPanelClearMethod;
					if (methodInfo5 != null)
					{
						methodInfo5.Invoke(obj3, null);
					}
				}
			}
			if (methodInfo4 != null)
			{
				methodInfo4.Invoke(obj, null);
				return true;
			}
			FieldInfo fieldInfo = cachedTipPanelField;
			object obj4 = ((fieldInfo != null) ? fieldInfo.GetValue(obj) : null);
			if (obj4 != null)
			{
				FieldInfo field = obj4.GetType().GetField("_tipClassifies", BindingFlags.Instance | BindingFlags.NonPublic);
				IDictionary dictionary = ((field != null) ? (field.GetValue(obj4) as IDictionary) : null);
				if (dictionary != null)
				{
					foreach (object value in dictionary.Values)
					{
						if (value != null)
						{
							MethodInfo method2 = value.GetType().GetMethod("CloseTip", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(Type) }, null);
							if (!(method2 == null))
							{
								method2.Invoke(value, new object[1] { type2 });
							}
						}
					}
					if (methodInfo2 != null && methodInfo2.Invoke(obj, new object[1] { type2 }) == null)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private unsafe bool TryCloseAlertRewardPopupViaTipManagerMono()
	{
		try
		{
			ResolveAuraFarmRuntimeMethodsViaMono();
			if (!EnsureAuraMonoApiReady() || !AttachAuraMonoThread() || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null || auraMonoStringNew == null || auraMonoTypeGetTypeMethodPtr == IntPtr.Zero)
			{
				return false;
			}
			IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTLevelAndEntity", "XDTLevelAndEntity.dll" });
			IntPtr intPtr2 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, "XDTGame.UI.Panel.Tip", "TipManager") : IntPtr.Zero);
			if (intPtr2 == IntPtr.Zero)
			{
				intPtr2 = FindAuraMonoClassAcrossLoadedAssemblies("XDTGame.UI.Panel.Tip", "TipManager");
			}
			IntPtr intPtr3 = ((intPtr != IntPtr.Zero) ? auraMonoClassFromName(intPtr, "XDTGame.UI.Panel", "AlertRewardPanel") : IntPtr.Zero);
			if (intPtr3 == IntPtr.Zero)
			{
				intPtr3 = FindAuraMonoClassAcrossLoadedAssemblies("XDTGame.UI.Panel", "AlertRewardPanel");
			}
			if (intPtr2 == IntPtr.Zero || intPtr3 == IntPtr.Zero)
			{
				return false;
			}
			IntPtr intPtr4 = auraMonoClassGetMethodFromName(intPtr2, "get_Instance", 0);
			IntPtr intPtr5 = auraMonoClassGetMethodFromName(intPtr2, "GetTip", 1);
			IntPtr intPtr6 = auraMonoClassGetMethodFromName(intPtr3, "Clear", 0);
			IntPtr intPtr7 = auraMonoClassGetMethodFromName(intPtr3, "Display", 0);
			if (intPtr4 == IntPtr.Zero || intPtr5 == IntPtr.Zero || intPtr6 == IntPtr.Zero || intPtr7 == IntPtr.Zero)
			{
				return false;
			}
			IntPtr zero = IntPtr.Zero;
			IntPtr exc = IntPtr.Zero;
			zero = auraMonoRuntimeInvoke(intPtr4, IntPtr.Zero, IntPtr.Zero, ref exc);
			if (exc != IntPtr.Zero || zero == IntPtr.Zero)
			{
				return false;
			}
			string[] array = new string[2] { "XDTGame.UI.Panel.AlertRewardPanel, XDTLevelAndEntity", "XDTGame.UI.Panel.AlertRewardPanel, XDTLevelAndEntity.dll" };
			IntPtr intPtr8 = IntPtr.Zero;
			for (int i = 0; i < array.Length; i++)
			{
				if (!(intPtr8 == IntPtr.Zero))
				{
					break;
				}
				IntPtr intPtr9 = auraMonoStringNew(auraMonoRootDomain, array[i]);
				if (!(intPtr9 == IntPtr.Zero))
				{
					exc = IntPtr.Zero;
					IntPtr* ptr = stackalloc IntPtr[1];
					*ptr = intPtr9;
					intPtr8 = auraMonoRuntimeInvoke(auraMonoTypeGetTypeMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
					if (exc != IntPtr.Zero)
					{
						intPtr8 = IntPtr.Zero;
					}
				}
			}
			if (intPtr8 == IntPtr.Zero)
			{
				return false;
			}
			IntPtr zero2 = IntPtr.Zero;
			exc = IntPtr.Zero;
			IntPtr* ptr2 = stackalloc IntPtr[1];
			*ptr2 = intPtr8;
			zero2 = auraMonoRuntimeInvoke(intPtr5, zero, (IntPtr)ptr2, ref exc);
			if (exc != IntPtr.Zero || zero2 == IntPtr.Zero)
			{
				return false;
			}
			exc = IntPtr.Zero;
			auraMonoRuntimeInvoke(intPtr6, zero2, IntPtr.Zero, ref exc);
			if (exc != IntPtr.Zero)
			{
				return false;
			}
			exc = IntPtr.Zero;
			auraMonoRuntimeInvoke(intPtr7, zero2, IntPtr.Zero, ref exc);
			if (exc != IntPtr.Zero)
			{
				return false;
			}
			exc = IntPtr.Zero;
			IntPtr intPtr10 = auraMonoRuntimeInvoke(intPtr5, zero, (IntPtr)ptr2, ref exc);
			return exc == IntPtr.Zero && intPtr10 == IntPtr.Zero;
		}
		catch
		{
			return false;
		}
	}

	private bool DirectClickGameButtonReturn(GameObject buttonObj)
	{
		if ((Object)(object)buttonObj == (Object)null || !buttonObj.activeInHierarchy)
		{
			return false;
		}
		try
		{
			DirectClickGameButton(buttonObj);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool TryInvokeAlertRewardPanelConfirm(GameObject rewardPanel)
	{
		if ((Object)(object)rewardPanel == (Object)null)
		{
			return false;
		}
		try
		{
			Transform[] array = (Transform[])(object)new Transform[3]
			{
				rewardPanel.transform,
				rewardPanel.transform.parent,
				((Object)(object)rewardPanel.transform.parent != (Object)null) ? rewardPanel.transform.parent.parent : null
			};
			foreach (Transform val in array)
			{
				if ((Object)(object)val == (Object)null)
				{
					continue;
				}
				Component[] array2 = Il2CppArrayBase<Component>.op_Implicit(((Component)val).GetComponents<Component>());
				foreach (Component val2 in array2)
				{
					if ((Object)(object)val2 == (Object)null)
					{
						continue;
					}
					Type type = ((object)val2).GetType();
					if ((type.Name ?? string.Empty).Equals("AlertRewardPanel", StringComparison.OrdinalIgnoreCase))
					{
						MethodInfo method = type.GetMethod("ClickConfirm", BindingFlags.Instance | BindingFlags.NonPublic);
						if (method != null)
						{
							object[] parameters = ((method.GetParameters().Length == 1) ? new object[1] : null);
							method.Invoke(val2, parameters);
							return true;
						}
						MethodInfo method2 = type.GetMethod("Display", BindingFlags.Instance | BindingFlags.NonPublic);
						if (method2 != null)
						{
							method2.Invoke(val2, null);
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool TryClickNpcChatIcon()
	{
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			try
			{
				GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Bottom/TrackingPanel(Clone)/tracking_bar@w/tracking_common@list/IconsBarWidget(Clone)/root_visible@go/cells@t/cells@list");
				if ((Object)(object)val != (Object)null)
				{
					Transform val2 = null;
					string text = string.Empty;
					int num = int.MinValue;
					int childCount = val.transform.childCount;
					for (int i = 0; i < childCount; i++)
					{
						Transform child = val.transform.GetChild(i);
						if ((Object)(object)child == (Object)null || !((Component)child).gameObject.activeInHierarchy)
						{
							continue;
						}
						Il2CppArrayBase<Image> componentsInChildren = ((Component)child).GetComponentsInChildren<Image>(true);
						if (componentsInChildren == null || componentsInChildren.Length == 0)
						{
							continue;
						}
						string text2 = string.Empty;
						for (int j = 0; j < componentsInChildren.Length; j++)
						{
							Image val3 = componentsInChildren[j];
							if (!((Object)(object)val3 == (Object)null) && !((Object)(object)val3.sprite == (Object)null))
							{
								string text3 = (((Object)val3).name ?? string.Empty).ToLowerInvariant();
								string text4 = (((Object)val3.sprite).name ?? string.Empty).ToLowerInvariant();
								if (text3.Contains("icon@img@btn") || text4.Contains("ui_dynamic_interaction_"))
								{
									text2 = text4;
									break;
								}
								if (string.IsNullOrEmpty(text2))
								{
									text2 = text4;
								}
							}
						}
						if (!string.IsNullOrEmpty(text2))
						{
							int num2 = 0;
							if (text2.Contains("ui_dynamic_interaction_301(clone)") || text2.EndsWith("_301"))
							{
								num2 += 120;
							}
							else if (text2.Contains("ui_dynamic_interaction_3010(clone)") || text2.EndsWith("_3010"))
							{
								num2 += 90;
							}
							if (text2.Contains("chat") || text2.Contains("talk") || text2.Contains("bubble") || text2.Contains("dialog"))
							{
								num2 += 40;
							}
							if (num2 > num)
							{
								num = num2;
								val2 = child;
								text = text2;
							}
						}
					}
					if ((Object)(object)val2 != (Object)null && num > 0)
					{
						Transform val4 = val2.Find("root_visible@go/icon@img@btn");
						if ((Object)(object)val4 != (Object)null)
						{
							Button component = ((Component)val4).GetComponent<Button>();
							if ((Object)(object)component != (Object)null && ((Selectable)component).interactable)
							{
								((UnityEvent)component.onClick).Invoke();
								MelonLogger.Msg("[AutoBuy] Clicked interaction icon: " + text);
								return true;
							}
							if (SimulateClick(((Component)val4).gameObject))
							{
								MelonLogger.Msg("[AutoBuy] SimClicked interaction icon: " + text);
								return true;
							}
						}
						Button componentInChildren = ((Component)val2).GetComponentInChildren<Button>(true);
						if ((Object)(object)componentInChildren != (Object)null && ((Selectable)componentInChildren).interactable)
						{
							((UnityEvent)componentInChildren.onClick).Invoke();
							MelonLogger.Msg("[AutoBuy] Clicked best IconsBarWidget cell: " + text);
							return true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Msg("[AutoBuy] IconsBarWidget search error: " + ex.Message);
			}
			foreach (Image item in Object.FindObjectsOfType<Image>())
			{
				if ((Object)(object)item == (Object)null || (Object)(object)item.sprite == (Object)null || !((Component)item).gameObject.activeInHierarchy)
				{
					continue;
				}
				string text5 = ((Object)item.sprite).name.ToLowerInvariant();
				if (!text5.Contains("chat") && !text5.Contains("talk") && !text5.Contains("bubble") && !text5.Contains("dialog") && !text5.Contains("petplay"))
				{
					continue;
				}
				Button componentInParent = ((Component)item).GetComponentInParent<Button>();
				if ((Object)(object)componentInParent != (Object)null && ((Selectable)componentInParent).interactable)
				{
					((UnityEvent)componentInParent.onClick).Invoke();
					MelonLogger.Msg("[AutoBuy] Clicked chat Button");
					return true;
				}
				Transform val5 = ((Component)item).transform;
				for (int k = 0; k < 6; k++)
				{
					if (!((Object)(object)val5 != (Object)null))
					{
						break;
					}
					if (SimulateClick(((Component)val5).gameObject))
					{
						MelonLogger.Msg("[AutoBuy] Simulated click on chat UI");
						return true;
					}
					val5 = val5.parent;
				}
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Msg("[AutoBuy] TryClickNpcChatIcon error: " + ex2.Message);
		}
		try
		{
			Transform[] array = Il2CppArrayBase<Transform>.op_Implicit(Object.FindObjectsOfType<Transform>());
			foreach (Transform val6 in array)
			{
				try
				{
					if ((Object)(object)val6 == (Object)null)
					{
						continue;
					}
					string name = ((Object)val6).name;
					if (string.IsNullOrEmpty(name) || (!name.Contains("CommonIconForDialog") && !name.Contains("CommonIconForCookNormalDialog") && !name.Contains("CommonIconForCookDangerDialog") && !name.Contains("CommonIconForRecycleDialog")))
					{
						continue;
					}
					Button componentInChildren2 = ((Component)val6).GetComponentInChildren<Button>(true);
					if ((Object)(object)componentInChildren2 != (Object)null && ((Selectable)componentInChildren2).interactable)
					{
						((UnityEvent)componentInChildren2.onClick).Invoke();
						MelonLogger.Msg("[AutoBuy] Clicked preferred icon '" + name + "'");
						GameObject val7 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
						if ((Object)(object)val7 != (Object)null && val7.activeInHierarchy)
						{
							return true;
						}
					}
					Image componentInChildren3 = ((Component)val6).GetComponentInChildren<Image>(true);
					if (!((Object)(object)componentInChildren3 != (Object)null))
					{
						continue;
					}
					Button componentInParent2 = ((Component)componentInChildren3).GetComponentInParent<Button>();
					if (componentInParent2 != null && ((Selectable)componentInParent2).interactable)
					{
						((UnityEvent)componentInParent2.onClick).Invoke();
						MelonLogger.Msg("[AutoBuy] Clicked preferred image button '" + name + "'");
						GameObject val8 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
						if ((Object)(object)val8 != (Object)null && val8.activeInHierarchy)
						{
							return true;
						}
					}
					if (SimulateClick(((Component)componentInChildren3).gameObject))
					{
						MelonLogger.Msg("[AutoBuy] SimClicked preferred image '" + name + "'");
						GameObject val9 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
						if ((Object)(object)val9 != (Object)null && val9.activeInHierarchy)
						{
							return true;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex3)
		{
			MelonLogger.Msg("[AutoBuy] Preferred icon search error: " + ex3.Message);
		}
		try
		{
			Camera main = Camera.main;
			if ((Object)(object)main != (Object)null)
			{
				Il2CppArrayBase<Text> obj2 = Object.FindObjectsOfType<Text>();
				Il2CppArrayBase<Image> val10 = Object.FindObjectsOfType<Image>();
				foreach (Text item2 in obj2)
				{
					try
					{
						if ((Object)(object)item2 == (Object)null || !((Component)item2).gameObject.activeInHierarchy)
						{
							continue;
						}
						string text6 = item2.text ?? "";
						if (string.IsNullOrWhiteSpace(text6))
						{
							continue;
						}
						Transform transform = ((Component)item2).transform;
						GameObject obj3 = GameObject.Find("GameApp/startup_root(Clone)");
						if (!transform.IsChildOf((obj3 != null) ? obj3.transform : null))
						{
							continue;
						}
						Vector3 position = ((Component)item2).transform.position;
						Vector3 val11 = main.WorldToScreenPoint(position);
						if (val11.z < 0f)
						{
							continue;
						}
						foreach (Image item3 in val10)
						{
							if ((Object)(object)item3 == (Object)null || !((Component)item3).gameObject.activeInHierarchy)
							{
								continue;
							}
							Vector3 val12 = main.WorldToScreenPoint(((Component)item3).transform.position);
							if (!(val12.z < 0f) && Vector2.Distance(new Vector2(val11.x, val11.y), new Vector2(val12.x, val12.y)) < 140f)
							{
								Button componentInParent3 = ((Component)item3).GetComponentInParent<Button>();
								if ((Object)(object)componentInParent3 != (Object)null && ((Selectable)componentInParent3).interactable)
								{
									((UnityEvent)componentInParent3.onClick).Invoke();
									MelonLogger.Msg("[AutoBuy] Clicked nearby UI '" + ((Object)item3).name + "' near name '" + text6 + "'");
									return true;
								}
								if (SimulateClick(((Component)item3).gameObject))
								{
									MelonLogger.Msg("[AutoBuy] SimClicked nearby UI '" + ((Object)item3).name + "' near name '" + text6 + "'");
									return true;
								}
							}
						}
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex4)
		{
			MelonLogger.Msg("[AutoBuy] Fallback detection error: " + ex4.Message);
		}
		return false;
	}

	private bool ClickDialogueOptionByTitle(string title)
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				return false;
			}
			Transform val2 = val.transform.Find("AniRoot@go@ani/option@w/option@list/Viewport/Content");
			if ((Object)(object)val2 == (Object)null)
			{
				Il2CppArrayBase<Transform> componentsInChildren = val.GetComponentsInChildren<Transform>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Transform val3 = componentsInChildren[i];
					if ((Object)(object)val3 != (Object)null && ((Object)val3).name != null && ((Object)val3).name.Contains("ImageTextBtnWidget"))
					{
						val2 = val3.parent;
						break;
					}
				}
				if ((Object)(object)val2 == (Object)null)
				{
					return false;
				}
			}
			string value = title.ToLowerInvariant();
			int childCount = val2.childCount;
			for (int j = 0; j < childCount; j++)
			{
				Transform child = val2.GetChild(j);
				if ((Object)(object)child == (Object)null)
				{
					continue;
				}
				Transform val4 = child.Find("AniRoot@go@ani/cell@btn/title@txt");
				Text val5 = null;
				if ((Object)(object)val4 != (Object)null)
				{
					val5 = ((Component)val4).GetComponent<Text>();
				}
				if ((Object)(object)val5 == (Object)null)
				{
					val5 = ((Component)child).GetComponentInChildren<Text>(true);
				}
				if ((Object)(object)val5 != (Object)null && val5.text != null && val5.text.ToLowerInvariant().Contains(value))
				{
					Button componentInChildren = ((Component)child).GetComponentInChildren<Button>(true);
					if ((Object)(object)componentInChildren != (Object)null && ((Selectable)componentInChildren).interactable)
					{
						((UnityEvent)componentInChildren.onClick).Invoke();
						MelonLogger.Msg("[AutoBuy] Selected dialog option \"" + val5.text + "\"");
						return true;
					}
					if (SimulateClick(((Component)child).gameObject))
					{
						MelonLogger.Msg("[AutoBuy] SimClicked dialog option \"" + val5.text + "\"");
						return true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AutoBuy] ClickDialogueOptionByTitle error: " + ex.Message);
		}
		return false;
	}

	private bool ClickDialogueOptionByKeywords(string[] keywords)
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				return false;
			}
			Transform val2 = val.transform.Find("AniRoot@go@ani/option@w/option@list/Viewport/Content");
			if ((Object)(object)val2 == (Object)null || val2.childCount <= 0)
			{
				return false;
			}
			int num = -1;
			int num2 = int.MinValue;
			for (int i = 0; i < val2.childCount; i++)
			{
				Transform child = val2.GetChild(i);
				if ((Object)(object)child == (Object)null || !((Component)child).gameObject.activeInHierarchy)
				{
					continue;
				}
				string text = string.Empty;
				Transform obj = child.Find("AniRoot@go@ani/cell@btn/title@txt");
				Text val3 = ((obj != null) ? ((Component)obj).GetComponent<Text>() : null) ?? ((Component)child).GetComponentInChildren<Text>(true);
				if ((Object)(object)val3 != (Object)null && !string.IsNullOrEmpty(val3.text))
				{
					text = val3.text.ToLowerInvariant();
				}
				int num3 = 0;
				if (!string.IsNullOrEmpty(text))
				{
					foreach (string text2 in keywords)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							string value = text2.ToLowerInvariant();
							if (text.Contains(value))
							{
								num3 += 20;
							}
						}
					}
					if (text.Contains("cooking store"))
					{
						num3 += 100;
					}
					else if (text.Contains("cook") && text.Contains("store"))
					{
						num3 += 80;
					}
				}
				Image[] array = Il2CppArrayBase<Image>.op_Implicit(((Component)child).GetComponentsInChildren<Image>(true));
				foreach (Image val4 in array)
				{
					if (!((Object)(object)val4 == (Object)null) && !((Object)(object)val4.sprite == (Object)null))
					{
						string text3 = ((Object)val4.sprite).name.ToLowerInvariant();
						if (text3.Contains("shop") || text3.Contains("store") || text3.Contains("cart"))
						{
							num3 += 25;
						}
					}
				}
				if (num3 > num2)
				{
					num2 = num3;
					num = i;
				}
			}
			if (num < 0 || num2 <= 0)
			{
				return false;
			}
			Transform child2 = val2.GetChild(num);
			if ((Object)(object)child2 == (Object)null)
			{
				return false;
			}
			Button componentInChildren = ((Component)child2).GetComponentInChildren<Button>(true);
			if ((Object)(object)componentInChildren != (Object)null && ((Selectable)componentInChildren).interactable)
			{
				((UnityEvent)componentInChildren.onClick).Invoke();
				MelonLogger.Msg("[AutoBuy] Selected dialog option by keyword score=" + num2);
				return true;
			}
			if (SimulateClick(((Component)child2).gameObject))
			{
				MelonLogger.Msg("[AutoBuy] SimClicked dialog option by keyword score=" + num2);
				return true;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AutoBuy] ClickDialogueOptionByKeywords error: " + ex.Message);
		}
		return false;
	}

	private bool HasDialogueOptionsVisible()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				return false;
			}
			Transform val2 = val.transform.Find("AniRoot@go@ani/option@w/option@list/Viewport/Content");
			if ((Object)(object)val2 == (Object)null)
			{
				return false;
			}
			if (val2.childCount <= 0)
			{
				return false;
			}
			for (int i = 0; i < val2.childCount; i++)
			{
				Transform child = val2.GetChild(i);
				if (!((Object)(object)child == (Object)null) && ((Component)child).gameObject.activeInHierarchy)
				{
					Text componentInChildren = ((Component)child).GetComponentInChildren<Text>(true);
					if ((Object)(object)componentInChildren != (Object)null && !string.IsNullOrWhiteSpace(componentInChildren.text))
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool TryAdvanceDialogueText()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
			if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
			{
				return false;
			}
			Button[] array = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
			foreach (Button val2 in array)
			{
				if (!((Object)(object)val2 == (Object)null) && ((Selectable)val2).interactable && ((Component)val2).gameObject.activeInHierarchy)
				{
					string text = (((Object)val2).name ?? string.Empty).ToLowerInvariant();
					if (text.Contains("next") || text.Contains("continue") || text.Contains("skip") || text.Contains("content"))
					{
						((UnityEvent)val2.onClick).Invoke();
						return true;
					}
				}
			}
			string[] array2 = new string[7] { "AniRoot@go@ani/main@go/DialogMsgWidget@go@w/content@go/text@list@t/Viewport/textContent@t/DialogueTextWidget(Clone)/content@txt", "AniRoot@go@ani/main@go/DialogMsgWidget@go@w/content@go/bg", "AniRoot@go@ani/content@w", "AniRoot@go@ani/content@w/content@txt", "AniRoot@go@ani/content@w/content@go", "AniRoot@go@ani/main@go/DialogMsgWidget@go@w/content@go", "AniRoot@go@ani" };
			bool flag = false;
			for (int j = 0; j < array2.Length; j++)
			{
				Transform val3 = val.transform.Find(array2[j]);
				if (!((Object)(object)val3 == (Object)null) && ((Component)val3).gameObject.activeInHierarchy && SimulateClick(((Component)val3).gameObject))
				{
					flag = true;
				}
			}
			if (flag)
			{
				return true;
			}
			Transform val4 = val.transform.Find("AniRoot@go@ani/option@w/option@list/Viewport/Content");
			Button[] array3 = Il2CppArrayBase<Button>.op_Implicit(val.GetComponentsInChildren<Button>(true));
			foreach (Button val5 in array3)
			{
				if (!((Object)(object)val5 == (Object)null) && ((Selectable)val5).interactable && ((Component)val5).gameObject.activeInHierarchy && (!((Object)(object)val4 != (Object)null) || !((Component)val5).transform.IsChildOf(val4)))
				{
					string text2 = (((Object)val5).name ?? string.Empty).ToLowerInvariant();
					if (!text2.Contains("back") && !text2.Contains("exit") && !text2.Contains("close") && !text2.Contains("cancel"))
					{
						((UnityEvent)val5.onClick).Invoke();
						return true;
					}
				}
			}
			return SimulateClick(val);
		}
		catch
		{
		}
		return false;
	}

	private bool TryClickVisibleCookingStoreItemByMatch(Transform content, string match)
	{
		if ((Object)(object)content == (Object)null)
		{
			return false;
		}
		for (int i = 0; i < content.childCount; i++)
		{
			Transform child = content.GetChild(i);
			if ((Object)(object)child == (Object)null)
			{
				continue;
			}
			Transform val = child.Find("AniRoot@ani/info@group/titleName/name@txt") ?? child.Find("AniRoot@ani/info@group/titleName/titleNameNormal_img");
			string text = null;
			if ((Object)(object)val != (Object)null)
			{
				Text component = ((Component)val).GetComponent<Text>();
				if ((Object)(object)component != (Object)null)
				{
					text = component.text;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Text componentInChildren = ((Component)child).GetComponentInChildren<Text>(true);
				if ((Object)(object)componentInChildren != (Object)null)
				{
					text = componentInChildren.text;
				}
			}
			if (string.IsNullOrEmpty(text) || text.IndexOf(match, StringComparison.InvariantCultureIgnoreCase) < 0)
			{
				continue;
			}
			Transform val2 = child.Find("AniRoot@ani/card@btn") ?? child.Find("card@btn");
			if ((Object)(object)val2 != (Object)null)
			{
				Button val3 = ((Component)val2).GetComponent<Button>() ?? ((Component)val2).GetComponentInChildren<Button>(true);
				if ((Object)(object)val3 != (Object)null && ((Selectable)val3).interactable)
				{
					((UnityEvent)val3.onClick).Invoke();
					MelonLogger.Msg("[AutoBuy] Clicked item " + text);
					return true;
				}
				if (SimulateClick(((Component)val2).gameObject))
				{
					MelonLogger.Msg("[AutoBuy] SimClicked item " + text);
					return true;
				}
			}
		}
		return false;
	}

	private static void SetCookingStoreScrollPosition(ScrollRect scrollRect, float normalized)
	{
		if (!((Object)(object)scrollRect == (Object)null))
		{
			scrollRect.verticalNormalizedPosition = Mathf.Clamp01(normalized);
		}
	}

	private bool ClickCookingStoreItemByMatch(string match)
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/ShopPanel(Clone)");
			if ((Object)(object)val == (Object)null)
			{
				return false;
			}
			Transform val2 = val.transform.Find("goods@scroll");
			Transform val3 = val.transform.Find("goods@scroll/Content");
			if ((Object)(object)val3 == (Object)null)
			{
				return false;
			}
			if (val3.childCount == 0)
			{
				MelonLogger.Msg("[AutoBuy] Shop content empty - will retry shortly");
				return false;
			}
			ScrollRect val4 = null;
			if ((Object)(object)val2 != (Object)null)
			{
				val4 = ((Component)val2).GetComponent<ScrollRect>() ?? ((Component)val2).GetComponentInChildren<ScrollRect>(true);
			}
			if (TryClickVisibleCookingStoreItemByMatch(val3, match))
			{
				return true;
			}
			if ((Object)(object)val4 != (Object)null)
			{
				if (autoBuyShopScrollStep < 0)
				{
					autoBuyShopScrollStep = 0;
					SetCookingStoreScrollPosition(val4, 1f);
					return false;
				}
				if (autoBuyShopScrollStep < 12)
				{
					autoBuyShopScrollStep++;
					float normalized = 1f - (float)autoBuyShopScrollStep / 12f;
					SetCookingStoreScrollPosition(val4, normalized);
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AutoBuy] ClickCookingStoreItemByMatch error: " + ex.Message);
		}
		return false;
	}

	private int GetSalePanelCurrentCount(GameObject sale)
	{
		try
		{
			Transform val = sale.transform.Find("AniRoot/popup/content/bottom/countControl@w@go/countControl@go");
			if ((Object)(object)val == (Object)null)
			{
				val = sale.transform.Find("AniRoot/popup/content/bottom/countControl@go");
			}
			if ((Object)(object)val != (Object)null)
			{
				foreach (Text componentsInChild in ((Component)val).GetComponentsInChildren<Text>(true))
				{
					if (!((Object)(object)componentsInChild == (Object)null) && !string.IsNullOrEmpty(componentsInChild.text))
					{
						string text = componentsInChild.text.Trim();
						if (int.TryParse(text, out var result))
						{
							return result;
						}
						string text2 = new string(text.Where((char c) => char.IsDigit(c)).ToArray());
						if (text2.Length > 0 && int.TryParse(text2, out result))
						{
							return result;
						}
					}
				}
			}
		}
		catch
		{
		}
		return -1;
	}

	private bool ClickSaleAddMore(GameObject sale)
	{
		try
		{
			Transform val = sale.transform.Find("AniRoot/popup/content/bottom/countControl@w@go/countControl@go/addMore@btn") ?? sale.transform.Find("AniRoot/popup/content/bottom/countControl@go/addMore@btn");
			if ((Object)(object)val != (Object)null)
			{
				Button component = ((Component)val).GetComponent<Button>();
				if ((Object)(object)component != (Object)null && ((Selectable)component).interactable)
				{
					((UnityEvent)component.onClick).Invoke();
					MelonLogger.Msg("[AutoBuy] Clicked +10");
					return true;
				}
				if (SimulateClick(((Component)val).gameObject))
				{
					MelonLogger.Msg("[AutoBuy] SimClicked +10");
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool ClickSalePurchase(GameObject sale)
	{
		try
		{
			Transform val = sale.transform.Find("AniRoot/popup/operators/buy@btn") ?? sale.transform.Find("AniRoot/popup/operators/buy@btn/buy@btn");
			if ((Object)(object)val != (Object)null)
			{
				Button val2 = ((Component)val).GetComponent<Button>() ?? ((Component)val).GetComponentInChildren<Button>(true);
				if ((Object)(object)val2 != (Object)null && ((Selectable)val2).interactable)
				{
					((UnityEvent)val2.onClick).Invoke();
					MelonLogger.Msg("[AutoBuy] Clicked Purchase");
					return true;
				}
				if (SimulateClick(((Component)val).gameObject))
				{
					MelonLogger.Msg("[AutoBuy] SimClicked Purchase");
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void RunAutoBuyLogic()
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!autoBuyEnabled)
			{
				if (autoBuyForcedGameSpeed)
				{
					gameSpeed = Mathf.Max(1f, autoBuyPreviousGameSpeed);
					autoBuyForcedGameSpeed = false;
				}
				return;
			}
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime >= autoBuyPopupCloseRetryAt && TryCloseAutoBuyObtainedPopup())
			{
				autoBuyPopupCloseRetryAt = unscaledTime + 0.12f;
				autoBuyStepTimer = unscaledTime + 0.12f;
				return;
			}
			if (unscaledTime >= autoBuyPopupCloseRetryAt)
			{
				autoBuyPopupCloseRetryAt = unscaledTime + 0.2f;
			}
			switch (autoBuySubState)
			{
			case 1:
				if (teleportFramesRemaining <= 0)
				{
					autoBuySubState = 12;
					autoBuyStepTimer = unscaledTime + 3f;
					MelonLogger.Msg("[AutoBuy] Arrived at nearby position, waiting 3s before approaching NPC");
				}
				break;
			case 12:
				if (!(unscaledTime < autoBuyStepTimer))
				{
					TeleportToLocation(autoBuyTargetPos);
					autoBuySubState = 2;
					autoBuyStepTimer = unscaledTime + 0.8f;
					MelonLogger.Msg("[AutoBuy] Teleporting to NPC front position");
				}
				break;
			case 2:
				if (!(unscaledTime < autoBuyStepTimer))
				{
					if (TryClickNpcChatIcon())
					{
						autoBuyStepTimer = unscaledTime + 0.5f;
					}
					else
					{
						autoBuyStepTimer = unscaledTime + 0.12f;
					}
					GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/DialoguePanel(Clone)");
					if ((Object)(object)val != (Object)null && val.activeInHierarchy)
					{
						autoBuySubState = 3;
						autoBuyStepTimer = unscaledTime + 0.2f;
						MelonLogger.Msg("[AutoBuy] Dialogue opened");
					}
				}
				break;
			case 3:
				if (unscaledTime < autoBuyStepTimer)
				{
					break;
				}
				if (!HasDialogueOptionsVisible())
				{
					if (TryAdvanceDialogueText())
					{
						MelonLogger.Msg("[AutoBuy] Advanced dialogue text, waiting for options");
					}
					autoBuyStepTimer = unscaledTime + 0.12f;
				}
				else if (ClickDialogueOptionByKeywords(new string[3] { "cooking store", "cook", "store" }))
				{
					autoBuySubState = 31;
					autoBuyStepTimer = unscaledTime + 0.25f;
					autoBuyShopWaitStartedAt = unscaledTime;
					autoBuyStoreSelectRetryCount++;
					MelonLogger.Msg("[AutoBuy] Selected Cooking Store, waiting for shop content");
				}
				else
				{
					autoBuyStepTimer = unscaledTime + 0.15f;
				}
				break;
			case 31:
			{
				if (unscaledTime < autoBuyStepTimer)
				{
					break;
				}
				GameObject val5 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/ShopPanel(Clone)");
				if ((Object)(object)val5 != (Object)null && val5.activeInHierarchy)
				{
					Transform val6 = val5.transform.Find("goods@scroll/Content");
					if ((Object)(object)val6 != (Object)null && val6.childCount > 0)
					{
						autoBuySubState = 4;
						autoBuyStepTimer = unscaledTime + 0.12f;
						MelonLogger.Msg("[AutoBuy] ShopPanel populated, proceeding to buy");
					}
					else
					{
						MelonLogger.Msg("[AutoBuy] Waiting for ShopPanel content to populate...");
						autoBuyStepTimer = unscaledTime + 0.25f;
					}
					break;
				}
				if (ClickDialogueOptionByKeywords(new string[3] { "cooking store", "cook", "store" }))
				{
					autoBuyStoreSelectRetryCount++;
					autoBuyStepTimer = unscaledTime + 0.25f;
					MelonLogger.Msg("[AutoBuy] Retried Cooking Store option while waiting for shop");
					break;
				}
				if (TryAdvanceDialogueText())
				{
					autoBuyStepTimer = unscaledTime + 0.12f;
					break;
				}
				if (autoBuyShopWaitStartedAt <= 0f)
				{
					autoBuyShopWaitStartedAt = unscaledTime;
				}
				if (unscaledTime - autoBuyShopWaitStartedAt > 2.5f)
				{
					MelonLogger.Msg("[AutoBuy] Shop panel did not open yet, returning to Cooking Store selection");
					autoBuySubState = 3;
					autoBuyStepTimer = unscaledTime + 0.1f;
					autoBuyShopWaitStartedAt = 0f;
				}
				else
				{
					autoBuyStepTimer = unscaledTime + 0.25f;
				}
				break;
			}
			case 4:
			{
				if (unscaledTime < autoBuyStepTimer)
				{
					break;
				}
				if (autoBuyCurrentIngredientIndex >= autoBuyIngredientsMatch.Length)
				{
					autoBuySubState = 5;
					autoBuyStepTimer = unscaledTime + 3f;
					MelonLogger.Msg("[AutoBuy] Finished ingredient loop, waiting 3s before return");
					break;
				}
				string text = autoBuyIngredientsMatch[autoBuyCurrentIngredientIndex];
				if (autoBuyPurchasedCount >= autoBuyMaxPerIngredient)
				{
					autoBuyPurchasedCount = 0;
					autoBuyCurrentIngredientIndex++;
					autoBuyShopScrollStep = -1;
					autoBuyStepTimer = unscaledTime + 0.1f;
					break;
				}
				if (ClickCookingStoreItemByMatch(text))
				{
					autoBuyShopScrollStep = -1;
					autoBuySubState = 41;
					autoBuyStepTimer = unscaledTime + 0.12f;
					MelonLogger.Msg("[AutoBuy] Opened purchase dialog for " + text);
					break;
				}
				GameObject val3 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Full/ShopPanel(Clone)");
				Transform val4 = (((Object)(object)val3 != (Object)null) ? val3.transform.Find("goods@scroll/Content") : null);
				if ((Object)(object)val3 != (Object)null && (Object)(object)val4 != (Object)null && val4.childCount == 0)
				{
					MelonLogger.Msg("[AutoBuy] Shop content empty for item " + text + ", retrying shortly");
					autoBuyStepTimer = unscaledTime + 0.25f;
					break;
				}
				if (autoBuyShopScrollStep >= 0 && autoBuyShopScrollStep < 12)
				{
					autoBuyStepTimer = unscaledTime + 0.15f;
					break;
				}
				autoBuyPurchasedCount = 0;
				autoBuyCurrentIngredientIndex++;
				autoBuyShopScrollStep = -1;
				autoBuyStepTimer = unscaledTime + 0.2f;
				MelonLogger.Msg("[AutoBuy] Item " + text + " not found or sold out, skipping");
				break;
			}
			case 41:
			{
				if (unscaledTime < autoBuyStepTimer)
				{
					break;
				}
				GameObject val2 = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Top/SalePanel(Clone)");
				if ((Object)(object)val2 == (Object)null || !val2.activeInHierarchy)
				{
					autoBuyPurchasedCount = 0;
					autoBuyCurrentIngredientIndex++;
					autoBuyShopScrollStep = -1;
					autoBuyStepTimer = unscaledTime + 0.2f;
					autoBuySubState = 4;
					MelonLogger.Msg("[AutoBuy] Sale panel not found, skipping");
					break;
				}
				int num = GetSalePanelCurrentCount(val2);
				if (num < 0)
				{
					num = 1;
				}
				if (num >= autoBuyMaxPerIngredient)
				{
					if (ClickSalePurchase(val2))
					{
						autoBuyPurchasedCount = autoBuyMaxPerIngredient;
						MelonLogger.Msg($"[AutoBuy] Purchased {autoBuyPurchasedCount} items");
					}
					autoBuyPurchasedCount = 0;
					autoBuyCurrentIngredientIndex++;
					autoBuyShopScrollStep = -1;
					autoBuySubState = 4;
					autoBuyStepTimer = unscaledTime + 0.25f;
					break;
				}
				int num2 = Mathf.Min(Mathf.CeilToInt((float)(autoBuyMaxPerIngredient - num) / 10f), 3);
				bool flag = false;
				for (int i = 0; i < num2; i++)
				{
					if (ClickSaleAddMore(val2))
					{
						flag = true;
					}
				}
				autoBuyStepTimer = unscaledTime + 0.12f;
				if (!flag)
				{
					if (ClickSalePurchase(val2))
					{
						autoBuyPurchasedCount = autoBuyMaxPerIngredient;
					}
					autoBuyPurchasedCount = 0;
					autoBuyCurrentIngredientIndex++;
					autoBuyShopScrollStep = -1;
					autoBuySubState = 4;
					autoBuyStepTimer = unscaledTime + 0.25f;
				}
				break;
			}
			case 5:
				CloseAutoBuyPanels();
				if (!(unscaledTime < autoBuyStepTimer))
				{
					StopAutoBuy("Done, returning");
				}
				break;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[AutoBuy] Run error: " + ex.Message);
			StopAutoBuy("Error");
		}
	}

	private string GetPatrolPath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "patrol_points.json");
	}

	private void SavePatrolPoints()
	{
		try
		{
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg("Patrol points saved!");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error saving patrol points: " + ex.Message);
		}
	}

	private void LoadPatrolPoints()
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				patrolPoints.Clear();
				foreach (SerializableVector3 point in unifiedConfigData.Patrol.Points)
				{
					if (point != null)
					{
						patrolPoints.Add(point.ToVector3());
					}
				}
				MelonLogger.Msg($"Loaded {patrolPoints.Count} patrol points.");
				return;
			}
			string patrolPath = GetPatrolPath();
			if (!File.Exists(patrolPath))
			{
				return;
			}
			string text = File.ReadAllText(patrolPath);
			patrolPoints.Clear();
			string[] array = text.Split('{');
			foreach (string text2 in array)
			{
				if (text2.Contains("\"x\":"))
				{
					float num = float.Parse(ExtractJsonVal(text2, "\"x\":"), NumberStyles.Float, CultureInfo.InvariantCulture);
					float num2 = float.Parse(ExtractJsonVal(text2, "\"y\":"), NumberStyles.Float, CultureInfo.InvariantCulture);
					float num3 = float.Parse(ExtractJsonVal(text2, "\"z\":"), NumberStyles.Float, CultureInfo.InvariantCulture);
					patrolPoints.Add(new Vector3(num, num2, num3));
				}
			}
			MelonLogger.Msg($"Loaded {patrolPoints.Count} patrol points.");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error loading patrol points: " + ex.Message);
		}
	}

	private string ExtractJsonVal(string src, string key)
	{
		int num = src.IndexOf(key) + key.Length;
		int num2 = src.IndexOf(",", num);
		if (num2 == -1)
		{
			num2 = src.IndexOf("}", num);
		}
		return src.Substring(num, num2 - num).Trim();
	}

	private string GetCookingPatrolSaveDirectory()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData", "cooking_patrol_saves");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private string SanitizeCookingPatrolSaveName(string name)
	{
		string text = (string.IsNullOrWhiteSpace(name) ? "" : name.Trim());
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return "";
	}

	private string GetCookingPatrolPath(string saveName = null)
	{
		string text = SanitizeCookingPatrolSaveName(saveName ?? cookingPatrolSaveName);
		return Path.Combine(GetCookingPatrolSaveDirectory(), text + ".json");
	}

	private List<string> GetCookingPatrolSaveNames()
	{
		UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
		if (unifiedConfigData != null)
		{
			List<string> list = new List<string>();
			foreach (NamedCookingPatrolSave cookingPatrolSafe in unifiedConfigData.CookingPatrolSaves)
			{
				string text = SanitizeCookingPatrolSaveName(cookingPatrolSafe?.Name);
				if (!string.IsNullOrWhiteSpace(text) && !list.Contains(text))
				{
					list.Add(text);
				}
			}
			list.Sort(StringComparer.OrdinalIgnoreCase);
			return list;
		}
		List<string> list2 = new List<string>();
		try
		{
			string[] files = Directory.GetFiles(GetCookingPatrolSaveDirectory(), "*.json");
			for (int i = 0; i < files.Length; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
				if (!string.IsNullOrWhiteSpace(fileNameWithoutExtension) && !list2.Contains(fileNameWithoutExtension))
				{
					list2.Add(fileNameWithoutExtension);
				}
			}
		}
		catch
		{
		}
		list2.Sort(StringComparer.OrdinalIgnoreCase);
		return list2;
	}

	private bool DeleteCookingPatrolSave(string saveName)
	{
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		string safeName = SanitizeCookingPatrolSaveName(saveName);
		if (string.IsNullOrEmpty(safeName))
		{
			AddMenuNotification("Enter a save name to delete", new Color(1f, 0.5f, 0.5f));
			return false;
		}
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				if (unifiedConfigData.CookingPatrolSaves.RemoveAll((NamedCookingPatrolSave s) => string.Equals(SanitizeCookingPatrolSaveName(s?.Name), safeName, StringComparison.OrdinalIgnoreCase)) <= 0)
				{
					AddMenuNotification("Save not found: " + safeName, new Color(1f, 0.5f, 0.5f));
					return false;
				}
				SaveUnifiedConfig(unifiedConfigData);
				MelonLogger.Msg("Deleted cooking patrol save '" + safeName + "'.");
				AddMenuNotification("Deleted: " + safeName, new Color(1f, 0.75f, 0.45f));
				return true;
			}
			string cookingPatrolPath = GetCookingPatrolPath(safeName);
			if (!File.Exists(cookingPatrolPath))
			{
				AddMenuNotification("Save not found: " + safeName, new Color(1f, 0.5f, 0.5f));
				return false;
			}
			File.Delete(cookingPatrolPath);
			MelonLogger.Msg("Deleted cooking patrol save '" + safeName + "'.");
			AddMenuNotification("Deleted: " + safeName, new Color(1f, 0.75f, 0.45f));
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error deleting cooking patrol save: " + ex.Message);
			AddMenuNotification("Failed to delete patrol save", new Color(1f, 0.4f, 0.4f));
			return false;
		}
	}

	private string GetTreeFarmPatrolPath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "tree_farm_patrol_points.json");
	}

	private void SaveCookingPatrolPoints(string saveName = null)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string text = SanitizeCookingPatrolSaveName(saveName ?? cookingPatrolSaveName);
			if (string.IsNullOrEmpty(text))
			{
				AddMenuNotification("Enter a save name before saving", new Color(1f, 0.5f, 0.5f));
				return;
			}
			cookingPatrolSaveName = text;
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg($"Cooking patrol points saved to '{text}'! ({cookingPatrolPoints.Count} points with rotations)");
			AddMenuNotification("Cooking patrol saved: " + text, new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error saving cooking patrol points: " + ex.Message);
			AddMenuNotification("Failed to save cooking patrol", new Color(1f, 0.4f, 0.4f));
		}
	}

	private void LoadCookingPatrolPoints(string saveName = null)
	{
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string safeName = SanitizeCookingPatrolSaveName(saveName ?? cookingPatrolSaveName);
			if (string.IsNullOrEmpty(safeName))
			{
				AddMenuNotification("Enter a save name before loading", new Color(1f, 0.5f, 0.5f));
				return;
			}
			cookingPatrolSaveName = safeName;
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				NamedCookingPatrolSave namedCookingPatrolSave = unifiedConfigData.CookingPatrolSaves.FirstOrDefault((NamedCookingPatrolSave s) => string.Equals(SanitizeCookingPatrolSaveName(s?.Name), safeName, StringComparison.OrdinalIgnoreCase));
				if (namedCookingPatrolSave == null)
				{
					MelonLogger.Msg("Cooking patrol slot '" + safeName + "' not found.");
					AddMenuNotification("Patrol save not found: " + safeName, new Color(1f, 0.5f, 0.5f));
					return;
				}
				cookingPatrolPoints.Clear();
				foreach (CookingPatrolPoint point in namedCookingPatrolSave.Points)
				{
					if (point != null)
					{
						cookingPatrolPoints.Add(point);
					}
				}
				MelonLogger.Msg($"Loaded {cookingPatrolPoints.Count} cooking patrol points from '{safeName}' (with rotations: true).");
				AddMenuNotification("Cooking patrol loaded: " + safeName, new Color(0.55f, 0.88f, 1f));
				return;
			}
			string cookingPatrolPath = GetCookingPatrolPath(safeName);
			if (!File.Exists(cookingPatrolPath))
			{
				MelonLogger.Msg("Cooking patrol slot '" + safeName + "' not found.");
				AddMenuNotification("Patrol save not found: " + safeName, new Color(1f, 0.5f, 0.5f));
				return;
			}
			cookingPatrolPoints.Clear();
			string text = File.ReadAllText(cookingPatrolPath);
			bool flag = text.Contains("\"Rotation\"");
			int num = text.IndexOf("[");
			int num2 = text.LastIndexOf("]");
			if (num == -1 || num2 == -1)
			{
				return;
			}
			string text2 = text.Substring(num + 1, num2 - num - 1);
			if (flag)
			{
				string[] array = text2.Split(new string[1] { "    }" }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text3 in array)
				{
					if (!text3.Contains("Position"))
					{
						continue;
					}
					int num4 = text3.IndexOf("\"Position\"");
					if (num4 != -1)
					{
						int num5 = text3.IndexOf("{", num4);
						int num6 = text3.IndexOf("}", num5);
						string block = text3.Substring(num5, num6 - num5 + 1);
						float num7 = ExtractCoordinate(block, "x");
						float num8 = ExtractCoordinate(block, "y");
						float num9 = ExtractCoordinate(block, "z");
						int num10 = text3.IndexOf("\"Rotation\"");
						Quaternion identity = Quaternion.identity;
						if (num10 != -1)
						{
							int num11 = text3.IndexOf("{", num10);
							int num12 = text3.IndexOf("}", num11);
							string block2 = text3.Substring(num11, num12 - num11 + 1);
							float num13 = ExtractCoordinate(block2, "x");
							float num14 = ExtractCoordinate(block2, "y");
							float num15 = ExtractCoordinate(block2, "z");
							float num16 = ExtractCoordinate(block2, "w");
							((Quaternion)(ref identity))._002Ector(num13, num14, num15, num16);
						}
						cookingPatrolPoints.Add(new CookingPatrolPoint(new Vector3(num7, num8, num9), identity));
					}
				}
			}
			else
			{
				string[] array = text2.Split(new string[1] { "}," }, StringSplitOptions.RemoveEmptyEntries);
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					string text4 = array[num3].Trim().Trim('{').Trim('}')
						.Trim(',');
					if (!string.IsNullOrEmpty(text4))
					{
						float num17 = ExtractCoordinate(text4, "\"x\"");
						float num18 = ExtractCoordinate(text4, "\"y\"");
						float num19 = ExtractCoordinate(text4, "\"z\"");
						cookingPatrolPoints.Add(new CookingPatrolPoint(new Vector3(num17, num18, num19), Quaternion.identity));
					}
				}
			}
			MelonLogger.Msg($"Loaded {cookingPatrolPoints.Count} cooking patrol points from '{safeName}' (with rotations: {flag}).");
			AddMenuNotification("Cooking patrol loaded: " + safeName, new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error loading cooking patrol points: " + ex.Message);
			AddMenuNotification("Failed to load cooking patrol", new Color(1f, 0.4f, 0.4f));
		}
	}

	private void SaveTreeFarmPatrolPoints()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg($"Tree farm patrol points saved! ({treeFarmPoints.Count} points with rotations)");
			AddMenuNotification($"Tree farm points saved ({treeFarmPoints.Count})", new Color(0.55f, 0.88f, 1f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error saving tree farm patrol points: " + ex.Message);
			AddMenuNotification("Failed to save tree farm points", new Color(1f, 0.4f, 0.4f));
		}
	}

	private void LoadTreeFarmPatrolPoints()
	{
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				treeFarmPoints.Clear();
				foreach (TreeFarmPatrolPoint point in unifiedConfigData.TreeFarmPatrol.Points)
				{
					if (point != null)
					{
						treeFarmPoints.Add(point);
					}
				}
				MelonLogger.Msg($"Loaded {treeFarmPoints.Count} tree farm patrol points (with rotations: true).");
				return;
			}
			string treeFarmPatrolPath = GetTreeFarmPatrolPath();
			if (!File.Exists(treeFarmPatrolPath))
			{
				MelonLogger.Msg("Tree farm patrol points file not found.");
				AddMenuNotification("No saved tree farm points found", new Color(1f, 0.55f, 0.55f));
				return;
			}
			treeFarmPoints.Clear();
			string text = File.ReadAllText(treeFarmPatrolPath);
			bool flag = text.Contains("\"Rotation\"");
			int num = text.IndexOf("[");
			int num2 = text.LastIndexOf("]");
			if (num == -1 || num2 == -1)
			{
				return;
			}
			string text2 = text.Substring(num + 1, num2 - num - 1);
			if (flag)
			{
				string[] array = text2.Split(new string[1] { "    }" }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text3 in array)
				{
					if (!text3.Contains("Position"))
					{
						continue;
					}
					int num3 = text3.IndexOf("\"Position\"");
					if (num3 != -1)
					{
						int num4 = text3.IndexOf("{", num3);
						int num5 = text3.IndexOf("}", num4);
						string block = text3.Substring(num4, num5 - num4 + 1);
						float num6 = ExtractCoordinate(block, "x");
						float num7 = ExtractCoordinate(block, "y");
						float num8 = ExtractCoordinate(block, "z");
						int num9 = text3.IndexOf("\"Rotation\"");
						Quaternion identity = Quaternion.identity;
						if (num9 != -1)
						{
							int num10 = text3.IndexOf("{", num9);
							int num11 = text3.IndexOf("}", num10);
							string block2 = text3.Substring(num10, num11 - num10 + 1);
							float num12 = ExtractCoordinate(block2, "x");
							float num13 = ExtractCoordinate(block2, "y");
							float num14 = ExtractCoordinate(block2, "z");
							float num15 = ExtractCoordinate(block2, "w");
							((Quaternion)(ref identity))._002Ector(num12, num13, num14, num15);
						}
						treeFarmPoints.Add(new TreeFarmPatrolPoint(new Vector3(num6, num7, num8), identity));
					}
				}
			}
			else
			{
				string[] array = text2.Split(new string[1] { "}," }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string text4 = array[i].Trim().Trim('{').Trim('}')
						.Trim(',');
					if (!string.IsNullOrEmpty(text4))
					{
						float num16 = ExtractCoordinate(text4, "\"x\"");
						float num17 = ExtractCoordinate(text4, "\"y\"");
						float num18 = ExtractCoordinate(text4, "\"z\"");
						treeFarmPoints.Add(new TreeFarmPatrolPoint(new Vector3(num16, num17, num18), Quaternion.identity));
					}
				}
			}
			MelonLogger.Msg($"Loaded {treeFarmPoints.Count} tree farm patrol points (with rotations: {flag}).");
			AddMenuNotification($"Tree farm points loaded ({treeFarmPoints.Count})", new Color(0.45f, 1f, 0.55f));
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error loading tree farm patrol points: " + ex.Message);
			AddMenuNotification("Failed to load tree farm points", new Color(1f, 0.4f, 0.4f));
		}
	}

	private float ExtractCoordinate(string block, string coord)
	{
		string pattern = "\"?" + coord + "\"?:\\s*([+-]?\\d*\\.?\\d+([eE][+-]?\\d+)?)";
		Match match = Regex.Match(block, pattern);
		if (match.Success)
		{
			return float.Parse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture);
		}
		throw new FormatException("Could not find \"" + coord + "\" coordinate in block: " + block);
	}

	private void StartRepair()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (Time.time - lastRepairTriggerTime < resourceAutoRepairPauseSeconds)
		{
			MelonLogger.Msg($"[StartRepair] Ignored trigger due to debounce. Now={Time.time} LastTrigger={lastRepairTriggerTime} Wait={resourceAutoRepairPauseSeconds}");
			return;
		}
		if (isRepairing)
		{
			MelonLogger.Msg("[StartRepair] ignored re-entry (already repairing)");
			return;
		}
		lastRepairTriggerTime = Time.time;
		MelonLogger.Msg($"[StartRepair] invoked at Time.time={Time.time}");
		if (repairTeleportBackEnabled)
		{
			try
			{
				GameObject player = GetPlayer();
				if ((Object)(object)player != (Object)null)
				{
					Vector3 position = player.transform.position;
					Vector3 val = Vector3.zero;
					try
					{
						val = player.transform.forward;
					}
					catch
					{
						((Vector3)(ref val))._002Ector(0f, 0f, 1f);
					}
					Vector3 val2 = position - ((Vector3)(ref val)).normalized * repairTeleportBackDistance;
					val2.y = position.y;
					MelonLogger.Msg($"[StartRepair] Teleporting player backward from {position} to {val2}");
					TeleportTo(val2);
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Msg("[StartRepair] Teleport backward failed: " + ex.Message);
			}
		}
		isAutoRepairRunning = lastStartWasAutoRepair;
		lastStartWasAutoRepair = false;
		autoRepairUseCount = 0;
		autoRepairWaiting = false;
		try
		{
			string text = ((autoRepairType >= 0 && autoRepairType < autoRepairKeys.Length) ? autoRepairKeys[autoRepairType] : autoRepairKeys[0]);
			repairUsesTarget = ((!(text == "toolrestorer_toolrestorer_1")) ? 1 : 2);
		}
		catch
		{
			repairUsesTarget = 1;
		}
		isRepairing = true;
		repairStep = 0;
		scrollAttempts = 0;
		stepTimer = Time.time;
		resourceRepairPauseUntil = Time.time + resourceAutoRepairPauseSeconds;
	}

	private void StartAutoEat(bool forceSingleUse = false)
	{
		isAutoEating = true;
		autoEatStep = 0;
		autoEatScrollAttempts = 0;
		autoEatAttempts = 0;
		autoEatForceSingleUse = forceSingleUse;
		autoEatStepTimer = Time.time;
	}

	private void ExecuteRepairStep()
	{
		switch (repairStep)
		{
		case 0:
			if (OpenInventory())
			{
				repairStep++;
				stepTimer = Time.time + 0.5f;
			}
			else
			{
				isRepairing = false;
			}
			break;
		case 1:
			if (IsRepairKitVisible())
			{
				repairStep++;
				stepTimer = Time.time + 0.2f;
			}
			else if (scrollAttempts < 30)
			{
				ForceScrollDown();
				scrollAttempts++;
				stepTimer = Time.time;
			}
			else
			{
				CloseInventory();
				isRepairing = false;
			}
			break;
		case 2:
			if (ClickRepairKit())
			{
				repairStep++;
				stepTimer = Time.time;
			}
			else
			{
				CloseInventory();
				isRepairing = false;
			}
			break;
		case 3:
			if (ClickUseButton())
			{
				autoRepairUseCount++;
				CloseInventory();
				if (isAutoRepairRunning && autoRepairUseCount < repairUsesTarget)
				{
					autoRepairWaiting = true;
					autoRepairWaitTimer = Time.time + autoRepairWaitDuration;
					stepTimer = autoRepairWaitTimer;
					repairStep = 4;
				}
				else
				{
					isRepairing = false;
					repairStep = 0;
				}
			}
			else
			{
				CloseInventory();
				isRepairing = false;
				repairStep = 0;
			}
			break;
		case 4:
			if (autoRepairWaiting && Time.time >= autoRepairWaitTimer)
			{
				autoRepairWaiting = false;
				repairStep = 0;
				stepTimer = Time.time;
			}
			break;
		}
	}

	private void ExecuteAutoEatStep()
	{
		switch (autoEatStep)
		{
		case 0:
			if (!autoEatForceSingleUse && (IsEnergyFull() || !IsEnergyLow()))
			{
				isAutoEating = false;
				autoEatStep = 0;
				MelonLogger.Msg("[Auto Eat] Skipped - energy already sufficient (" + GetCurrentEnergyDisplay() + ")");
			}
			else if (OpenInventory())
			{
				autoEatStep++;
				autoEatStepTimer = Time.time + 0.5f;
			}
			else
			{
				isAutoEating = false;
				autoEatForceSingleUse = false;
			}
			break;
		case 1:
			if (IsFoodVisible())
			{
				autoEatStep++;
				autoEatStepTimer = Time.time + 0.2f;
			}
			else if (autoEatScrollAttempts < 30)
			{
				ForceScrollDown();
				autoEatScrollAttempts++;
				autoEatStepTimer = Time.time + 0.15f;
			}
			else
			{
				CloseInventory();
				isAutoEating = false;
				autoEatForceSingleUse = false;
			}
			break;
		case 2:
			if (ClickFoodItem())
			{
				autoEatStep++;
				autoEatStepTimer = Time.time;
			}
			else
			{
				CloseInventory();
				isAutoEating = false;
				autoEatForceSingleUse = false;
			}
			break;
		case 3:
			if (!autoEatForceSingleUse && (IsEnergyFull() || !IsEnergyLow()))
			{
				CloseInventory();
				isAutoEating = false;
				autoEatStep = 0;
				MelonLogger.Msg("[Auto Eat] Stopped before use - energy already sufficient (" + GetCurrentEnergyDisplay() + ")");
			}
			else if (ClickUseButton())
			{
				autoEatAttempts++;
				autoEatStep++;
				autoEatStepTimer = Time.time;
			}
			else
			{
				CloseInventory();
				isAutoEating = false;
				autoEatForceSingleUse = false;
			}
			break;
		case 4:
			if (autoEatForceSingleUse)
			{
				CloseInventory();
				isAutoEating = false;
				autoEatStep = 0;
				autoEatForceSingleUse = false;
				MelonLogger.Msg("[Auto Eat] Used selected food once (" + autoEatFoodOptions[autoEatFoodType] + ").");
				break;
			}
			if (IsEnergyLow() && !IsEnergyFull())
			{
				autoEatStep = 1;
				autoEatScrollAttempts = 0;
				autoEatStepTimer = Time.time;
				MelonLogger.Msg($"[Auto Eat] Energy still low ({GetCurrentEnergyDisplay()}), eating another {autoEatFoodOptions[autoEatFoodType]}... (attempt {autoEatAttempts})");
				break;
			}
			CloseInventory();
			isAutoEating = false;
			autoEatStep = 0;
			autoEatForceSingleUse = false;
			if (IsEnergyFull())
			{
				MelonLogger.Msg("[Auto Eat] Energy restored to maximum!");
			}
			else
			{
				MelonLogger.Msg($"[Auto Eat] Stopped after {autoEatAttempts} attempts - energy at {GetCurrentEnergyDisplay()}");
			}
			break;
		}
	}

	private void ForceScrollDown()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/bag1@unbreakscroll/Content");
		if ((Object)(object)val != (Object)null)
		{
			Vector3 localPosition = val.transform.localPosition;
			localPosition.y += 200f;
			val.transform.localPosition = localPosition;
		}
	}

	private Image[] GetBagPanelImages()
	{
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			return Array.Empty<Image>();
		}
		return Il2CppArrayBase<Image>.op_Implicit(val.GetComponentsInChildren<Image>(true));
	}

	private bool IsRepairKitVisible()
	{
		string text = "ui_item_normal_p_" + GetCurrentRepairKey();
		Image[] bagPanelImages = GetBagPanelImages();
		foreach (Image val in bagPanelImages)
		{
			if ((Object)(object)val != (Object)null && (Object)(object)val.sprite != (Object)null && ((Component)val).gameObject.activeInHierarchy && ((Object)val.sprite).name == text)
			{
				return true;
			}
		}
		return false;
	}

	private bool ClickRepairKit()
	{
		string text = "ui_item_normal_p_" + GetCurrentRepairKey();
		Image val = null;
		Image[] bagPanelImages = GetBagPanelImages();
		foreach (Image val2 in bagPanelImages)
		{
			if ((Object)(object)val2 != (Object)null && (Object)(object)val2.sprite != (Object)null && ((Component)val2).gameObject.activeInHierarchy && ((Object)val2.sprite).name == text)
			{
				val = val2;
				break;
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		Transform val3 = ((Component)val).transform;
		for (int j = 0; j < 5; j++)
		{
			if ((Object)(object)val3 == (Object)null)
			{
				break;
			}
			if (SimulateLegacyClick(((Component)val3).gameObject))
			{
				return true;
			}
			if (SimulateClick(((Component)val3).gameObject))
			{
				return true;
			}
			val3 = val3.parent;
		}
		return false;
	}

	private string GetCurrentFoodKey()
	{
		return autoEatFoodKeys[autoEatFoodType];
	}

	private string GetCurrentRepairKey()
	{
		return autoRepairKeys[autoRepairType];
	}

	private bool IsFoodVisible()
	{
		string currentFoodKey = GetCurrentFoodKey();
		Image[] bagPanelImages = GetBagPanelImages();
		foreach (Image val in bagPanelImages)
		{
			if ((Object)(object)val != (Object)null && (Object)(object)val.sprite != (Object)null && ((Component)val).gameObject.activeInHierarchy && ((Object)val.sprite).name.ToLowerInvariant().Contains(currentFoodKey))
			{
				return true;
			}
		}
		return false;
	}

	private bool ClickFoodItem()
	{
		string currentFoodKey = GetCurrentFoodKey();
		Image val = null;
		Image[] bagPanelImages = GetBagPanelImages();
		foreach (Image val2 in bagPanelImages)
		{
			if ((Object)(object)val2 != (Object)null && (Object)(object)val2.sprite != (Object)null && ((Component)val2).gameObject.activeInHierarchy && ((Object)val2.sprite).name.ToLowerInvariant().Contains(currentFoodKey))
			{
				val = val2;
				break;
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			return false;
		}
		Transform val3 = ((Component)val).transform;
		for (int j = 0; j < 5; j++)
		{
			if ((Object)(object)val3 == (Object)null)
			{
				break;
			}
			if (SimulateLegacyClick(((Component)val3).gameObject))
			{
				return true;
			}
			if (SimulateClick(((Component)val3).gameObject))
			{
				return true;
			}
			val3 = val3.parent;
		}
		return false;
	}

	private bool SimulateLegacyClick(GameObject target)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if ((Object)(object)target == (Object)null)
		{
			return false;
		}
		try
		{
			EventTrigger component = target.GetComponent<EventTrigger>();
			if ((Object)(object)component != (Object)null && component.triggers.Count > 0)
			{
				PointerEventData val = new PointerEventData(EventSystem.current);
				Enumerator<Entry> enumerator = component.triggers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Entry current = enumerator.Current;
					if ((int)current.eventID == 4 || (int)current.eventID == 2)
					{
						((UnityEvent<BaseEventData>)(object)current.callback).Invoke((BaseEventData)(object)val);
						return true;
					}
				}
			}
			return ExecuteEvents.Execute<IPointerClickHandler>(target, (BaseEventData)new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler) || ExecuteEvents.Execute<IPointerDownHandler>(target, (BaseEventData)new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
		}
		catch
		{
			return false;
		}
	}

	private bool SimulateClick(GameObject target)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		PointerEventData val = new PointerEventData(EnsureGameplayEventSystemAvailable());
		EventTrigger component = target.GetComponent<EventTrigger>();
		if ((Object)(object)component != (Object)null && component.triggers.Count > 0)
		{
			Enumerator<Entry> enumerator = component.triggers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Entry current = enumerator.Current;
				if ((int)current.eventID == 4 || (int)current.eventID == 2 || (int)current.eventID == 3 || (int)current.eventID == 15)
				{
					((UnityEvent<BaseEventData>)(object)current.callback).Invoke((BaseEventData)(object)val);
					return true;
				}
			}
		}
		if (ExecuteEvents.Execute<ISubmitHandler>(target, (BaseEventData)(object)val, ExecuteEvents.submitHandler) || ExecuteEvents.Execute<IPointerClickHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler) || ExecuteEvents.Execute<IPointerDownHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerDownHandler) || ExecuteEvents.Execute<IPointerUpHandler>(target, (BaseEventData)(object)val, ExecuteEvents.pointerUpHandler))
		{
			return true;
		}
		try
		{
			foreach (Component component2 in target.GetComponents<Component>())
			{
				if ((Object)(object)component2 == (Object)null)
				{
					continue;
				}
				Type type = ((object)component2).GetType();
				MethodInfo methodInfo = type.GetMethod("OnClick", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? type.GetMethod("Click", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) ?? type.GetMethod("OnPointerClick", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (!(methodInfo == null))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 0)
					{
						methodInfo.Invoke(component2, null);
						return true;
					}
					if (parameters.Length == 1)
					{
						methodInfo.Invoke(component2, new object[1] { val });
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool OpenInventory()
	{
		GameObject obj = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/right_layout@ani/top_right_layout@go@t/menu_bar@go/bag@go@btn@frame");
		Button val = ((obj != null) ? obj.GetComponent<Button>() : null);
		if ((Object)(object)val != (Object)null && ((Selectable)val).interactable)
		{
			((UnityEvent)val.onClick).Invoke();
			return true;
		}
		return false;
	}

	private bool ClickUseButton()
	{
		GameObject obj = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/tip@w@t/operate@go/operate1@btn");
		Button val = ((obj != null) ? obj.GetComponent<Button>() : null);
		if ((Object)(object)val != (Object)null && ((Selectable)val).interactable)
		{
			Text componentInChildren = ((Component)val).GetComponentInChildren<Text>();
			if ((Object)(object)componentInChildren == (Object)null)
			{
				((UnityEvent)val.onClick).Invoke();
				return true;
			}
			string text = ((componentInChildren.text == null) ? string.Empty : componentInChildren.text.Trim());
			if (text.Equals("Use", StringComparison.OrdinalIgnoreCase) || text.Equals("Eat", StringComparison.OrdinalIgnoreCase))
			{
				((UnityEvent)val.onClick).Invoke();
				return true;
			}
		}
		return false;
	}

	private void CloseInventory()
	{
		GameObject obj = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Scene/BagPanel(Clone)/close@btn");
		Button obj2 = ((obj != null) ? obj.GetComponent<Button>() : null);
		if (obj2 != null)
		{
			ButtonClickedEvent onClick = obj2.onClick;
			if (onClick != null)
			{
				((UnityEvent)onClick).Invoke();
			}
		}
	}

	private void StopAllAutoFishing()
	{
		if (autoFishLogic != null && autoFishLogic.autoFishEnabled)
		{
			autoFishLogic.ForceStop();
		}
		if (autoFishFarm != null && autoFishFarm.farmEnabled)
		{
			autoFishFarm.StopFarm();
		}
		showFishShadowRadar = false;
	}

	private float DrawBulkSelectorTab(int startY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected O, but got Unknown
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected O, but got Unknown
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)4,
			fontStyle = (FontStyle)1,
			fontSize = 14
		};
		GUIStyle val2 = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)4
		};
		val2.normal.textColor = Color.white;
		GUI.Label(new Rect(20f, (float)num, 260f, 25f), "INVENTORY BULK MANAGER", val);
		num += 30;
		if (DrawPrimaryActionButton(new Rect(20f, (float)num, 260f, 35f), "REFRESH & SCAN"))
		{
			RefreshBulkSelectorCache();
		}
		num += 40;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Detected Items: {discoveredItems.Count}");
		num += 20;
		GUI.Box(new Rect(20f, (float)num, 260f, 200f), "");
		Rect val3 = default(Rect);
		((Rect)(ref val3))._002Ector(22f, (float)num + 2f, 256f, 196f);
		Rect val4 = default(Rect);
		((Rect)(ref val4))._002Ector(0f, 0f, 235f, Mathf.Max(200f, (float)discoveredItems.Count * 28f));
		bulkSelectorScrollPos = GUI.BeginScrollView(val3, bulkSelectorScrollPos, val4);
		int num2 = 0;
		if (discoveredItems.Count == 0)
		{
			GUI.Label(new Rect(0f, 80f, 235f, 40f), "No items found.\nOpen inventory to scan.", val2);
		}
		else
		{
			foreach (string discoveredItem in discoveredItems)
			{
				bool flag = selectedBulkItemID == discoveredItem;
				string text = discoveredItem.Replace("ui_item_normal_p_", "").Replace("ui_item_normal_", "").ToUpper();
				string text2 = (flag ? "▶ " : "  ");
				if (GUI.Button(new Rect(2f, (float)num2, 235f, 26f), text2 + text, flag ? (themeSidebarButtonActiveStyle ?? GUI.skin.button) : (themeSidebarButtonStyle ?? GUI.skin.button)))
				{
					selectedBulkItemID = discoveredItem;
				}
				num2 += 28;
			}
		}
		GUI.EndScrollView();
		num += 205;
		bool num3 = !string.IsNullOrEmpty(selectedBulkItemID);
		GUI.Box(new Rect(20f, (float)num, 260f, 160f), "");
		int num4 = num + 10;
		if (num3)
		{
			int num5 = (slotCache.ContainsKey(selectedBulkItemID) ? slotCache[selectedBulkItemID].Count : 0);
			string text3 = selectedBulkItemID.Replace("ui_item_normal_p_", "").Replace("ui_item_normal_", "").ToUpper();
			GUI.Label(new Rect(30f, (float)num4, 240f, 20f), "SELECTED ITEM:");
			num4 += 18;
			GUIStyle val5 = new GUIStyle(GUI.skin.label)
			{
				fontStyle = (FontStyle)1
			};
			val5.normal.textColor = Color.cyan;
			GUI.Label(new Rect(30f, (float)num4, 240f, 20f), text3, val5);
			num4 += 22;
			GUI.Label(new Rect(30f, (float)num4, 240f, 20f), $"Available Stacks: {num5}");
			num4 += 25;
			if (DrawPrimaryActionButton(new Rect(30f, (float)num4, 240f, 30f), "QUICK SELECT ALL"))
			{
				ExecuteBulkSelection();
			}
			num4 += 35;
			if (DrawPrimaryActionButton(new Rect(30f, (float)num4, 240f, 30f), "QUICK SELL ALL"))
			{
				ExecuteBulkSell();
			}
		}
		else
		{
			GUI.Label(new Rect(20f, (float)num, 260f, 160f), "Select an item from the list\nto enable bulk actions", val2);
		}
		num += 165;
		GUIStyle val6 = new GUIStyle(GUI.skin.label)
		{
			fontSize = 10,
			alignment = (TextAnchor)4
		};
		val6.normal.textColor = Color.white;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Auto-detects items when viewing bag", val6);
		return (float)num + 40f;
	}

	private void ExecuteBulkSelection()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (!slotCache.ContainsKey(selectedBulkItemID))
		{
			MelonLogger.Msg("[BULK SELECTOR] No slots found for selected item!");
			return;
		}
		PointerEventData val = new PointerEventData(EventSystem.current);
		int num = 0;
		foreach (Transform item in slotCache[selectedBulkItemID])
		{
			if ((Object)(object)item == (Object)null || !((Component)item).gameObject.activeInHierarchy)
			{
				continue;
			}
			Transform val2 = item.Find("Root/add@w");
			if ((Object)(object)val2 != (Object)null && ((Component)val2).gameObject.activeInHierarchy)
			{
				for (int i = 0; i < 200; i++)
				{
					ExecuteEvents.Execute<IPointerClickHandler>(((Component)val2).gameObject, (BaseEventData)(object)val, ExecuteEvents.pointerClickHandler);
				}
				num++;
			}
		}
		string arg = selectedBulkItemID.Replace("ui_item_normal_p_", "").Replace("ui_item_normal_", "");
		MelonLogger.Msg($"[BULK SELECTOR] Executed 200 clicks on {num} slots for {arg}");
	}

	private void ExecuteBulkSell()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Popup/ItemSellPanel(Clone)/commonSidePicker@w/bagPanel@go/bottom@go/confirmButton@btn");
		if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
		{
			MelonLogger.Msg("[BULK SELL] Sell panel not found or not active! Make sure sell panel is open.");
			return;
		}
		PointerEventData val2 = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute<IPointerClickHandler>(val, (BaseEventData)(object)val2, ExecuteEvents.pointerClickHandler);
		string text = selectedBulkItemID.Replace("ui_item_normal_p_", "").Replace("ui_item_normal_", "");
		MelonLogger.Msg("[BULK SELL] Clicked sell button for " + text);
	}

	private void RefreshBulkSelectorCache()
	{
		discoveredItems.Clear();
		slotCache.Clear();
		selectedBulkItemID = "";
		Image[] array = Il2CppArrayBase<Image>.op_Implicit(Object.FindObjectsOfType<Image>(true));
		int num = 0;
		Image[] array2 = array;
		foreach (Image val in array2)
		{
			if (!((Object)(object)val.sprite != (Object)null) || !((Object)val.sprite).name.Contains("ui_item_normal"))
			{
				continue;
			}
			string name = ((Object)val.sprite).name;
			if (!discoveredItems.Contains(name))
			{
				discoveredItems.Add(name);
				num++;
			}
			Transform parent = ((Component)val).transform.parent;
			Transform val2 = ((parent != null) ? parent.parent : null);
			if ((Object)(object)val2 != (Object)null)
			{
				if (!slotCache.ContainsKey(name))
				{
					slotCache[name] = new List<Transform>();
				}
				if (!slotCache[name].Contains(val2))
				{
					slotCache[name].Add(val2);
				}
			}
		}
		MelonLogger.Msg($"[BULK SELECTOR] Cache refreshed! Found {num} unique items from {discoveredItems.Count} total detections.");
	}

	private unsafe float DrawSettingsTab(int startY)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Invalid comparison between Unknown and I4
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		if (settingsSubTab == 0)
		{
			return DrawSettingsMainTab(startY);
		}
		if (settingsSubTab == 2)
		{
			return DrawUiThemeTab(startY);
		}
		int num = startY;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)4,
			fontStyle = (FontStyle)1,
			fontSize = 14
		};
		GUI.Label(new Rect(113f, (float)num, 260f, 25f), "KEYBIND SETTINGS", val);
		num += 30;
		if (!string.IsNullOrEmpty(keyBindingActive))
		{
			GUI.Box(new Rect(20f, (float)num, 260f, 60f), "");
			GUIStyle val2 = new GUIStyle(GUI.skin.label)
			{
				alignment = (TextAnchor)4,
				fontStyle = (FontStyle)1
			};
			GUI.Label(new Rect(20f, (float)num + 10f, 260f, 20f), "PRESS ANY KEY FOR:", val2);
			val2.normal.textColor = Color.yellow;
			GUI.Label(new Rect(20f, (float)num + 30f, 260f, 20f), keyBindingActive.ToUpper(), val2);
			if (GUI.Button(new Rect(20f, (float)num + 60f, 260f, 30f), "CANCEL"))
			{
				keyBindingActive = "";
			}
			Event current = Event.current;
			if (current.isKey && (int)current.type == 4)
			{
				KeyCode val3 = current.keyCode;
				if ((int)val3 != 0)
				{
					string text = keyBindingActive;
					if ((int)val3 == 27)
					{
						val3 = (KeyCode)0;
					}
					switch (keyBindingActive)
					{
					case "Toggle Menu":
						keyToggleMenu = val3;
						break;
					case "Toggle Radar":
						keyToggleRadar = val3;
						break;
					case "Auto Foraging":
						keyAutoForaging = val3;
						break;
					case "Aura Farm":
						keyAuraFarm = val3;
						break;
					case "Auto Fish Farm (Auto Teleport)":
						keyAutoFishingTeleport = val3;
						break;
					case "Auto Fish (No Teleport)":
						keyAutoFish = val3;
						break;
					case "Auto Cook":
						keyAutoCook = val3;
						break;
					case "Bypass UI":
						keyBypassUI = val3;
						break;
					case "Disable All":
						keyDisableAll = val3;
						break;
					case "Inspect Player":
						keyInspectPlayer = val3;
						break;
					case "Inspect Move":
						keyInspectMove = val3;
						break;
					case "Auto Repair":
						keyAutoRepair = val3;
						break;
					case "Auto Join Friend":
						keyAutoJoinFriend = val3;
						break;
					case "Auto Snow Sculpture":
						autoSnowHotkey = val3;
						break;
					case "Noclip":
						keyNoclip = val3;
						break;
					case "Join Public":
						keyJoinPublic = val3;
						break;
					case "Join My Town":
						keyJoinMyTown = val3;
						break;
					case "Auto Eat":
						keyAutoEat = val3;
						break;
					case "Anti AFK":
						keyAntiAfk = val3;
						break;
					case "Bypass Overlap":
						keyBypassOverlap = val3;
						break;
					case "Bird Vacuum":
						keyBirdVacuum = val3;
						break;
					case "Game Speed 1x":
						keyGameSpeed1x = val3;
						break;
					case "Game Speed 2x":
						keyGameSpeed2x = val3;
						break;
					case "Game Speed 5x":
						keyGameSpeed5x = val3;
						break;
					case "Game Speed 10x":
						keyGameSpeed10x = val3;
						break;
					case "Equip Axe":
						keyEquipAxe = val3;
						break;
					case "Equip Net":
						keyEquipNet = val3;
						break;
					case "Equip Rod":
						keyEquipRod = val3;
						break;
					}
					keyBindingActive = "";
					keyBindAssignedAt = Time.unscaledTime;
					SaveKeybinds(showNotification: false);
					string text2 = (((int)val3 == 0) ? "None" : ((object)(*(KeyCode*)(&val3))/*cast due to .constrained prefix*/).ToString());
					AddMenuNotification(text + ": " + text2, new Color(uiAccentR, uiAccentG, uiAccentB));
				}
			}
			return (float)num + 450f;
		}
		DrawKeybindRow(ref num, "Toggle Menu", ref keyToggleMenu);
		DrawKeybindRow(ref num, "Toggle Radar", ref keyToggleRadar);
		DrawKeybindRow(ref num, "Auto Foraging", ref keyAutoForaging);
		DrawKeybindRow(ref num, "Aura Farm", ref keyAuraFarm);
		DrawKeybindRow(ref num, "Auto Fish (No Teleport)", ref keyAutoFish);
		DrawKeybindRow(ref num, "Auto Fishing (Teleport)", ref keyAutoFishingTeleport);
		DrawKeybindRow(ref num, "Auto Cook", ref keyAutoCook);
		DrawKeybindRow(ref num, "Bypass UI", ref keyBypassUI);
		DrawKeybindRow(ref num, "Disable All", ref keyDisableAll);
		DrawKeybindRow(ref num, "Inspect Player", ref keyInspectPlayer);
		DrawKeybindRow(ref num, "Inspect Move", ref keyInspectMove);
		DrawKeybindRow(ref num, "Auto Repair", ref keyAutoRepair);
		DrawKeybindRow(ref num, "Noclip", ref keyNoclip);
		DrawKeybindRow(ref num, "Join My Town", ref keyJoinMyTown);
		DrawKeybindRow(ref num, "Auto Eat", ref keyAutoEat);
		DrawKeybindRow(ref num, "Anti AFK", ref keyAntiAfk);
		DrawKeybindRow(ref num, "Auto Snow Sculpture", ref autoSnowHotkey);
		DrawKeybindRow(ref num, "Bypass Overlap", ref keyBypassOverlap);
		DrawKeybindRow(ref num, "Bird Vacuum", ref keyBirdVacuum);
		DrawKeybindRow(ref num, "Game Speed 1x", ref keyGameSpeed1x);
		DrawKeybindRow(ref num, "Game Speed 2x", ref keyGameSpeed2x);
		DrawKeybindRow(ref num, "Game Speed 5x", ref keyGameSpeed5x);
		DrawKeybindRow(ref num, "Game Speed 10x", ref keyGameSpeed10x);
		DrawKeybindRow(ref num, "Equip Axe", ref keyEquipAxe);
		DrawKeybindRow(ref num, "Equip Net", ref keyEquipNet);
		DrawKeybindRow(ref num, "Equip Rod", ref keyEquipRod);
		num += 6;
		if (DrawDangerActionButton(new Rect(20f, (float)num, 260f, 30f), "RESET TO DEFAULTS"))
		{
			keyToggleMenu = (KeyCode)277;
			keyToggleRadar = (KeyCode)0;
			keyAutoForaging = (KeyCode)0;
			keyAuraFarm = (KeyCode)0;
			keyAutoFish = (KeyCode)0;
			keyAutoFishingTeleport = (KeyCode)0;
			keyAutoCook = (KeyCode)0;
			keyBypassUI = (KeyCode)0;
			keyDisableAll = (KeyCode)0;
			keyInspectPlayer = (KeyCode)0;
			keyInspectMove = (KeyCode)0;
			keyAutoRepair = (KeyCode)0;
			keyAutoJoinFriend = (KeyCode)0;
			keyNoclip = (KeyCode)0;
			keyJoinPublic = (KeyCode)0;
			keyJoinMyTown = (KeyCode)0;
			keyAutoEat = (KeyCode)0;
			keyAntiAfk = (KeyCode)0;
			autoSnowHotkey = (KeyCode)0;
			keyBypassOverlap = (KeyCode)0;
			keyBirdVacuum = (KeyCode)0;
			keyGameSpeed1x = (KeyCode)0;
			keyGameSpeed2x = (KeyCode)0;
			keyGameSpeed5x = (KeyCode)0;
			keyGameSpeed10x = (KeyCode)0;
			keyEquipAxe = (KeyCode)0;
			keyEquipNet = (KeyCode)0;
			keyEquipRod = (KeyCode)0;
			notificationsEnabled = true;
			hideIdEnabled = false;
			showStatusOverlay = false;
			SaveKeybinds(showNotification: false);
			AddMenuNotification("Defaults restored (Toggle Menu: Insert)", new Color(1f, 0.75f, 0.75f));
		}
		return (float)num + 38f;
	}

	private float DrawSettingsMainTab(int startY)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		float num2 = 20f;
		float num3 = 320f;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)4,
			fontStyle = (FontStyle)1,
			fontSize = 14
		};
		GUI.Label(new Rect(num2 + 120f, (float)num, num3, 24f), "SETTINGS", val);
		num += 54;
		bool flag = DrawSwitchToggle(new Rect(num2, (float)num, num3, 24f), notificationsEnabled, "Enable Notifications");
		if (flag != notificationsEnabled)
		{
			notificationsEnabled = flag;
			SaveKeybinds(showNotification: false);
			if (notificationsEnabled)
			{
				AddMenuNotification("Notifications enabled", new Color(0.55f, 0.88f, 1f));
			}
		}
		num += 26;
		bool flag2 = DrawSwitchToggle(new Rect(num2, (float)num, num3, 24f), autoClickStartEnabled, "Auto Start on Lobby");
		if (flag2 != autoClickStartEnabled)
		{
			autoClickStartEnabled = flag2;
			SaveKeybinds(showNotification: false);
			if (autoClickStartEnabled)
			{
				AddMenuNotification("Auto Start enabled", new Color(0.55f, 0.88f, 1f));
			}
			else
			{
				AddMenuNotification("Auto Start disabled", new Color(0.88f, 0.6f, 0.6f));
			}
		}
		num += 26;
		bool flag3 = DrawSwitchToggle(new Rect(num2, (float)num, num3, 24f), hideIdEnabled, "Hide ID");
		if (flag3 != hideIdEnabled)
		{
			hideIdEnabled = flag3;
			SaveKeybinds(showNotification: false);
			if (hideIdEnabled)
			{
				AddMenuNotification("ID display hidden", new Color(0.55f, 0.88f, 1f));
			}
			else
			{
				AddMenuNotification("ID display shown", new Color(0.55f, 0.88f, 1f));
			}
		}
		num += 26;
		bool flag4 = DrawSwitchToggle(new Rect(num2, (float)num, num3, 24f), showStatusOverlay, "Show Status Overlay");
		if (flag4 != showStatusOverlay)
		{
			showStatusOverlay = flag4;
			SaveKeybinds(showNotification: false);
			if (showStatusOverlay)
			{
				AddMenuNotification("Status overlay enabled", new Color(0.55f, 0.88f, 1f));
			}
			else
			{
				AddMenuNotification("Status overlay disabled", new Color(0.88f, 0.6f, 0.6f));
			}
		}
		num += 26;
		bool flag5 = DrawSwitchToggle(new Rect(num2, (float)num, num3, 24f), blockGameUiWhenMenuOpen, "Block Input");
		if (flag5 != blockGameUiWhenMenuOpen)
		{
			blockGameUiWhenMenuOpen = flag5;
			SaveKeybinds(showNotification: false);
			if (blockGameUiWhenMenuOpen)
			{
				AddMenuNotification("Block Input Enabled", new Color(0.55f, 0.88f, 1f));
			}
			else
			{
				AddMenuNotification("Block Input Disabled", new Color(0.88f, 0.6f, 0.6f));
			}
		}
		num += 44;
		if (DrawPrimaryActionButton(new Rect(num2, (float)num, num3, 36f), "Join Friend"))
		{
			StartLobbyAutoJoinFriend("Manual button");
		}
		num += 44;
		if (DrawPrimaryActionButton(new Rect(num2, (float)num, num3, 36f), "Join My Town"))
		{
			StartLobbyAutoJoinMyTown("Manual button");
		}
		num += 44;
		if (DrawPrimaryActionButton(new Rect(num2, (float)num, num3, 36f), "Join Public"))
		{
			autoJoinFriendEnabled = false;
			autoClickStartEnabled = false;
			ClickButtonIfExistsReturn("GameApp/startup_root(Clone)/XDUIRoot/Full/LoginPanel(Clone)/AniRoot@queueanimation/startGame@btn");
		}
		return (float)num + 48f;
	}

	private float DrawUiThemeTab(int startY)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Invalid comparison between Unknown and I4
		//IL_0d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		float num2 = 20f;
		float num3 = 540f;
		float num4 = 32f;
		Color textColor = default(Color);
		((Color)(ref textColor))._002Ector(uiAccentR, uiAccentG, uiAccentB);
		Color fill = default(Color);
		((Color)(ref fill))._002Ector(1f, 1f, 1f, 0.03f);
		Color border = default(Color);
		((Color)(ref border))._002Ector(1f, 1f, 1f, 0.04f);
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)3,
			fontStyle = (FontStyle)1,
			fontSize = 14
		};
		GUIStyle val2 = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)3,
			fontStyle = (FontStyle)1,
			fontSize = 12
		};
		val2.normal.textColor = textColor;
		GUIStyle val3 = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)3,
			fontSize = 12
		};
		val3.normal.textColor = new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB, 0.9f);
		GUI.Label(new Rect(num2, (float)num, num3, 25f), "UI THEME", val);
		num += 32;
		GUI.Label(new Rect(num2, (float)num, num3, 20f), "Theme Colors", val2);
		num += 26;
		string[] array = new string[6] { "Accent", "Text", "Main Tab Text", "Sub Tab Text", "Panel Bg", "Content Bg" };
		int[] array2 = new int[6] { 0, 1, 2, 3, 5, 6 };
		Rect val4 = default(Rect);
		Rect val5 = default(Rect);
		for (int i = 0; i < array.Length; i++)
		{
			int num5 = array2[i];
			((Rect)(ref val4))._002Ector(num2, (float)num, num3, num4);
			DrawRoundedPanel(val4, 6f, fill, border, 1f, Color.clear);
			GUI.Label(new Rect(((Rect)(ref val4)).x + 12f, ((Rect)(ref val4)).y + 5f, 220f, 20f), array[i]);
			((Rect)(ref val5))._002Ector(((Rect)(ref val4)).xMax - 30f, ((Rect)(ref val4)).y + 6f, 18f, 18f);
			GUI.color = GetUiThemeColorTargetValue(num5);
			GUI.DrawTexture(val5, (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
			if (uiThemeColorTarget == num5 && uiThemePickerOpen)
			{
				GUI.DrawTexture(new Rect(((Rect)(ref val5)).x - 2f, ((Rect)(ref val5)).y - 2f, ((Rect)(ref val5)).width + 4f, 1f), (Texture)(object)Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(((Rect)(ref val5)).x - 2f, ((Rect)(ref val5)).yMax + 1f, ((Rect)(ref val5)).width + 4f, 1f), (Texture)(object)Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(((Rect)(ref val5)).x - 2f, ((Rect)(ref val5)).y - 1f, 1f, ((Rect)(ref val5)).height + 2f), (Texture)(object)Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(((Rect)(ref val5)).xMax + 1f, ((Rect)(ref val5)).y - 1f, 1f, ((Rect)(ref val5)).height + 2f), (Texture)(object)Texture2D.whiteTexture);
			}
			if (GUI.Button(val4, "", GUIStyle.none))
			{
				if (uiThemeColorTarget == num5 && uiThemePickerOpen)
				{
					uiThemePickerOpen = false;
				}
				else
				{
					uiThemeColorTarget = num5;
					uiThemeHexInput = ColorToHex(GetUiThemeColorTargetValue(uiThemeColorTarget));
					uiThemePickerOpen = true;
				}
			}
			num += 38;
		}
		num += 8;
		bool flag = false;
		Color uiThemeColorTargetValue = GetUiThemeColorTargetValue(uiThemeColorTarget);
		float num6 = default(float);
		float num7 = default(float);
		float num8 = default(float);
		Color.RGBToHSV(uiThemeColorTargetValue, ref num6, ref num7, ref num8);
		Color val6 = uiThemeColorTargetValue;
		if (uiThemePickerOpen)
		{
			EnsureUiPickerTextures(num6);
			Rect val7 = default(Rect);
			((Rect)(ref val7))._002Ector(num2, (float)num, 260f, 190f);
			Rect val8 = default(Rect);
			((Rect)(ref val8))._002Ector(num2 + 268f, (float)num, 18f, 190f);
			GUI.DrawTexture(val7, (Texture)(object)uiSvTexture);
			GUI.DrawTexture(val8, (Texture)(object)uiHueTexture);
			Event current = Event.current;
			if (((int)current.type == 0 || (int)current.type == 3) && current.button == 0)
			{
				if (((Rect)(ref val7)).Contains(current.mousePosition))
				{
					num7 = Mathf.Clamp01((current.mousePosition.x - ((Rect)(ref val7)).x) / ((Rect)(ref val7)).width);
					num8 = 1f - Mathf.Clamp01((current.mousePosition.y - ((Rect)(ref val7)).y) / ((Rect)(ref val7)).height);
					flag = true;
					current.Use();
				}
				else if (((Rect)(ref val8)).Contains(current.mousePosition))
				{
					num6 = 1f - Mathf.Clamp01((current.mousePosition.y - ((Rect)(ref val8)).y) / ((Rect)(ref val8)).height);
					EnsureUiPickerTextures(num6);
					flag = true;
					current.Use();
				}
			}
			float num9 = ((Rect)(ref val7)).x + num7 * ((Rect)(ref val7)).width;
			float num10 = ((Rect)(ref val7)).y + (1f - num8) * ((Rect)(ref val7)).height;
			GUI.color = Color.white;
			GUI.DrawTexture(new Rect(num9 - 1f, num10 - 6f, 2f, 12f), (Texture)(object)Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(num9 - 6f, num10 - 1f, 12f, 2f), (Texture)(object)Texture2D.whiteTexture);
			float num11 = ((Rect)(ref val8)).y + (1f - num6) * ((Rect)(ref val8)).height;
			GUI.DrawTexture(new Rect(((Rect)(ref val8)).x - 2f, num11 - 1f, ((Rect)(ref val8)).width + 4f, 2f), (Texture)(object)Texture2D.whiteTexture);
			val6 = Color.HSVToRGB(num6, num7, num8);
			if (flag)
			{
				SetUiThemeColorTargetValue(uiThemeColorTarget, val6);
				uiThemeHexInput = ColorToHex(val6);
			}
			Rect rect = default(Rect);
			((Rect)(ref rect))._002Ector(num2 + 304f, (float)num, 72f, 88f);
			Rect rect2 = default(Rect);
			((Rect)(ref rect2))._002Ector(num2 + 304f, (float)num + 102f, 72f, 88f);
			DrawRoundedPanel(rect, 6f, fill, border, 1f, Color.clear);
			DrawRoundedPanel(rect2, 6f, fill, border, 1f, Color.clear);
			GUI.color = val6;
			GUI.DrawTexture(new Rect(((Rect)(ref rect)).x + 8f, ((Rect)(ref rect)).y + 8f, 56f, 72f), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = uiThemeColorTargetValue;
			GUI.DrawTexture(new Rect(((Rect)(ref rect2)).x + 8f, ((Rect)(ref rect2)).y + 8f, 56f, 72f), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUI.Label(new Rect(num2 + 388f, (float)num + 10f, 120f, 18f), "Current");
			GUI.Label(new Rect(num2 + 388f, (float)num + 112f, 120f, 18f), "Original");
			num += 200;
			int num12 = Mathf.RoundToInt(val6.r * 255f);
			int num13 = Mathf.RoundToInt(val6.g * 255f);
			int num14 = Mathf.RoundToInt(val6.b * 255f);
			GUI.Label(new Rect(num2, (float)num, 260f, 18f), $"R:{num12}  G:{num13}  B:{num14}");
			GUI.Label(new Rect(num2 + 270f, (float)num, 240f, 18f), $"H:{Mathf.RoundToInt(num6 * 360f)}  S:{Mathf.RoundToInt(num7 * 100f)}  V:{Mathf.RoundToInt(num8 * 100f)}");
			num += 22;
			GUI.Label(new Rect(num2, (float)num, 40f, 20f), "Hex:");
			uiThemeHexInput = GUI.TextField(new Rect(num2 + 42f, (float)num, 140f, 24f), uiThemeHexInput);
			if (GUI.Button(new Rect(num2 + 190f, (float)num, 78f, 24f), "Apply") && TryParseHexColor(uiThemeHexInput, out var color))
			{
				SetUiThemeColorTargetValue(uiThemeColorTarget, color);
				uiThemeHexInput = ColorToHex(color);
				flag = true;
			}
			num += 34;
		}
		num += 6;
		GUI.Label(new Rect(num2, (float)num, num3, 20f), "Transparency", val2);
		num += 26;
		GUI.Label(new Rect(num2, (float)num, num3, 18f), $"Panel Alpha: {uiPanelAlpha:F2}");
		num += 18;
		float num15 = DrawAccentSlider(new Rect(num2, (float)num, num3, 20f), uiPanelAlpha, 0.15f, 1f);
		if (Math.Abs(num15 - uiPanelAlpha) > 0.001f)
		{
			uiPanelAlpha = num15;
			flag = true;
		}
		num += 26;
		GUI.Label(new Rect(num2, (float)num, num3, 18f), $"Content Alpha: {uiContentAlpha:F2}");
		num += 18;
		float num16 = DrawAccentSlider(new Rect(num2, (float)num, num3, 20f), uiContentAlpha, 0.15f, 1f);
		if (Math.Abs(num16 - uiContentAlpha) > 0.001f)
		{
			uiContentAlpha = num16;
			flag = true;
		}
		num += 32;
		if (flag)
		{
			uiAccentR = Mathf.Clamp01(uiAccentR);
			uiAccentG = Mathf.Clamp01(uiAccentG);
			uiAccentB = Mathf.Clamp01(uiAccentB);
			uiTextR = Mathf.Clamp01(uiTextR);
			uiTextG = Mathf.Clamp01(uiTextG);
			uiTextB = Mathf.Clamp01(uiTextB);
			uiMainTabTextR = Mathf.Clamp01(uiMainTabTextR);
			uiMainTabTextG = Mathf.Clamp01(uiMainTabTextG);
			uiMainTabTextB = Mathf.Clamp01(uiMainTabTextB);
			uiSubTabTextR = Mathf.Clamp01(uiSubTabTextR);
			uiSubTabTextG = Mathf.Clamp01(uiSubTabTextG);
			uiSubTabTextB = Mathf.Clamp01(uiSubTabTextB);
			uiPanelR = Mathf.Clamp01(uiPanelR);
			uiPanelG = Mathf.Clamp01(uiPanelG);
			uiPanelB = Mathf.Clamp01(uiPanelB);
			uiContentR = Mathf.Clamp01(uiContentR);
			uiContentG = Mathf.Clamp01(uiContentG);
			uiContentB = Mathf.Clamp01(uiContentB);
			uiPanelAlpha = Mathf.Clamp(uiPanelAlpha, 0.15f, 1f);
			uiContentAlpha = Mathf.Clamp(uiContentAlpha, 0.15f, 1f);
			InvalidateThemeCache();
			try
			{
				SaveUiTheme();
				AddMenuNotification("UI theme auto-saved", new Color(0.55f, 0.88f, 1f));
			}
			catch
			{
			}
		}
		if (DrawPrimaryActionButton(new Rect(num2, (float)num, 110f, 32f), "SAVE"))
		{
			SaveUiTheme();
		}
		if (DrawPrimaryActionButton(new Rect(num2 + 118f, (float)num, 110f, 32f), "LOAD"))
		{
			LoadUiTheme();
		}
		if (DrawDangerActionButton(new Rect(num2 + 236f, (float)num, 110f, 32f), "RESET"))
		{
			uiAccentR = 0.36f;
			uiAccentG = 0.7f;
			uiAccentB = 0.98f;
			uiTextR = 0.95f;
			uiTextG = 0.97f;
			uiTextB = 0.99f;
			uiMainTabTextR = 0.75f;
			uiMainTabTextG = 0.82f;
			uiMainTabTextB = 0.9f;
			uiSubTabTextR = 0.53f;
			uiSubTabTextG = 0.59f;
			uiSubTabTextB = 0.67f;
			uiWindowR = 0.055f;
			uiWindowG = 0.065f;
			uiWindowB = 0.085f;
			uiPanelR = 0.075f;
			uiPanelG = 0.085f;
			uiPanelB = 0.11f;
			uiContentR = 0.095f;
			uiContentG = 0.11f;
			uiContentB = 0.14f;
			uiWindowAlpha = 0.94f;
			uiPanelAlpha = 0.9f;
			uiContentAlpha = 0.86f;
			uiThemeHexInput = ColorToHex(new Color(uiAccentR, uiAccentG, uiAccentB));
			InvalidateThemeCache();
		}
		num += 42;
		GUI.Label(new Rect(num2, (float)num, num3, 40f), "Tip: Use SAVE to persist theme.\nConfig file: UserData/Config.json", val3);
		return (float)num + 50f;
	}

	private float DrawSelfTab(int startY)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		int num = startY + 25;
		if (selfSubTab == 0)
		{
			noclipEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), noclipEnabled, "Noclip");
			if (noclipEnabled)
			{
				GameObject player = GetPlayer();
				if ((Object)(object)player != (Object)null)
				{
					OverridePosition = player.transform.position;
				}
				OverridePlayerPosition = true;
			}
			else
			{
				OverridePlayerPosition = false;
			}
			num += 30;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Noclip Speed: {noclipSpeed:F1}");
			num += 22;
			float num2 = noclipSpeed;
			noclipSpeed = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), noclipSpeed, 5f, 50f);
			if (Math.Abs(noclipSpeed - num2) > 0.0001f)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 30;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Noclip Boost: {noclipBoostMultiplier:F1}x");
			num += 22;
			float num3 = noclipBoostMultiplier;
			noclipBoostMultiplier = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), noclipBoostMultiplier, 1f, 5f);
			if (Math.Abs(noclipBoostMultiplier - num3) > 0.0001f)
			{
				try
				{
					SaveKeybinds(showNotification: false);
				}
				catch
				{
				}
			}
			num += 30;
			bool flag = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), antiAfkEnabled, "Anti AFK (Auto Click)");
			if (flag != antiAfkEnabled)
			{
				antiAfkEnabled = flag;
				lastAntiAfkPulseAt = Time.unscaledTime;
				AutoFishLogic.SimulateMouseButton0 = false;
				AutoFishLogic.SimulateMouseButton0Down = false;
				antiAfkMouseDownClearAt = 0f;
				antiAfkMouseHoldClearAt = 0f;
				SaveKeybinds(showNotification: false);
				AddMenuNotification("Anti AFK " + (antiAfkEnabled ? "Enabled" : "Disabled"), antiAfkEnabled ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.55f, 0.55f));
			}
			num += 26;
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"AFK Click Interval: {antiAfkInterval:F0}s");
			num += 22;
			float num4 = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), antiAfkInterval, 5f, 120f);
			if (Math.Abs(num4 - antiAfkInterval) > 0.01f)
			{
				antiAfkInterval = num4;
				SaveKeybinds(showNotification: false);
			}
			num += 30;
			GUI.Label(new Rect(20f, (float)num, 260f, 120f), "Noclip: WASD + Space/Ctrl\nShift = Speed Boost");
			return (float)num + 160f;
		}
		if (selfSubTab == 1)
		{
			GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Building - Bypass Overlap");
			num += 26;
			bypassOverlapEnabled = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), bypassOverlapEnabled, "Bypass Overlap");
			bypassOverlapEnabledStatic = bypassOverlapEnabled;
			if (bypassOverlapEnabled && !bypassOverlapPatched)
			{
				EnsureBypassPatched();
			}
			num += 36;
			GUI.Label(new Rect(20f, (float)num, 260f, 120f), "Credits: • evermoreee12 for Bypass Overlap");
			return (float)num + 50f;
		}
		return (float)num + 50f;
	}

	private void EnsureUiPickerTextures(float hue)
	{
		if ((Object)(object)uiHueTexture == (Object)null)
		{
			uiHueTexture = CreateHueTexture(18, 180);
			themeTextures.Add(uiHueTexture);
		}
		if ((Object)(object)uiSvTexture == (Object)null || Math.Abs(uiPickerHueCached - hue) > 0.001f)
		{
			if ((Object)(object)uiSvTexture != (Object)null)
			{
				Object.Destroy((Object)(object)uiSvTexture);
				themeTextures.Remove(uiSvTexture);
			}
			uiSvTexture = CreateSvTexture(220, 180, hue);
			uiPickerHueCached = hue;
			themeTextures.Add(uiSvTexture);
		}
	}

	private Texture2D CreateHueTexture(int width, int height)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(width, height, (TextureFormat)4, false);
		((Object)val).hideFlags = (HideFlags)32;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		for (int i = 0; i < height; i++)
		{
			Color val2 = Color.HSVToRGB((float)i / (float)(height - 1), 1f, 1f);
			for (int j = 0; j < width; j++)
			{
				val.SetPixel(j, i, val2);
			}
		}
		val.Apply();
		return val;
	}

	private Texture2D CreateSvTexture(int width, int height, float hue)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = new Texture2D(width, height, (TextureFormat)4, false);
		((Object)val).hideFlags = (HideFlags)32;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		for (int i = 0; i < height; i++)
		{
			float num = (float)i / (float)(height - 1);
			for (int j = 0; j < width; j++)
			{
				float num2 = (float)j / (float)(width - 1);
				val.SetPixel(j, i, Color.HSVToRGB(hue, num2, num));
			}
		}
		val.Apply();
		return val;
	}

	private Color GetUiThemeColorTargetValue(int target)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		return (Color)(target switch
		{
			0 => new Color(uiAccentR, uiAccentG, uiAccentB), 
			1 => new Color(uiTextR, uiTextG, uiTextB), 
			2 => new Color(uiMainTabTextR, uiMainTabTextG, uiMainTabTextB), 
			3 => new Color(uiSubTabTextR, uiSubTabTextG, uiSubTabTextB), 
			4 => new Color(uiWindowR, uiWindowG, uiWindowB), 
			5 => new Color(uiPanelR, uiPanelG, uiPanelB), 
			_ => new Color(uiContentR, uiContentG, uiContentB), 
		});
	}

	private void SetUiThemeColorTargetValue(int target, Color color)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		switch (target)
		{
		case 0:
			uiAccentR = color.r;
			uiAccentG = color.g;
			uiAccentB = color.b;
			break;
		case 1:
			uiTextR = color.r;
			uiTextG = color.g;
			uiTextB = color.b;
			break;
		case 2:
			uiMainTabTextR = color.r;
			uiMainTabTextG = color.g;
			uiMainTabTextB = color.b;
			break;
		case 3:
			uiSubTabTextR = color.r;
			uiSubTabTextG = color.g;
			uiSubTabTextB = color.b;
			break;
		case 4:
			uiWindowR = color.r;
			uiWindowG = color.g;
			uiWindowB = color.b;
			break;
		case 5:
			uiPanelR = color.r;
			uiPanelG = color.g;
			uiPanelB = color.b;
			break;
		default:
			uiContentR = color.r;
			uiContentG = color.g;
			uiContentB = color.b;
			break;
		}
	}

	private string ColorToHex(Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.RoundToInt(Mathf.Clamp01(color.r) * 255f);
		int num2 = Mathf.RoundToInt(Mathf.Clamp01(color.g) * 255f);
		int num3 = Mathf.RoundToInt(Mathf.Clamp01(color.b) * 255f);
		return $"#{num:X2}{num2:X2}{num3:X2}";
	}

	private bool TryParseHexColor(string input, out Color color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		color = Color.white;
		if (string.IsNullOrWhiteSpace(input))
		{
			return false;
		}
		string text = input.Trim();
		if (text.StartsWith("#"))
		{
			text = text.Substring(1);
		}
		if (text.Length != 6)
		{
			return false;
		}
		if (!int.TryParse(text.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (!int.TryParse(text.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2))
		{
			return false;
		}
		if (!int.TryParse(text.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result3))
		{
			return false;
		}
		color = new Color((float)result / 255f, (float)result2 / 255f, (float)result3 / 255f, 1f);
		return true;
	}

	private void DrawKeybindRow(ref int y, string label, ref KeyCode key)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			wordWrap = true
		};
		float num = 140f;
		GUIContent val2 = new GUIContent(label);
		float num2 = val.CalcHeight(val2, num);
		num2 = Mathf.Max(num2, 20f);
		GUI.Label(new Rect(20f, (float)y, num, num2), label, val);
		string text = ((object)System.Runtime.CompilerServices.Unsafe.As<KeyCode, KeyCode>(ref key)/*cast due to .constrained prefix*/).ToString();
		if (text.StartsWith("Joystick"))
		{
			text = "Gamepad";
		}
		float num3 = 120f;
		float num4 = (float)y + ((num2 > 25f) ? ((num2 - 25f) * 0.5f) : 0f);
		if (GUI.Button(new Rect(160f, num4, num3, 25f), text))
		{
			keyBindingActive = label;
		}
		y += (int)(num2 + 10f);
	}

	private float DrawPatrolTab(int startY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		GUIStyle val = new GUIStyle(GUI.skin.label)
		{
			alignment = (TextAnchor)4,
			fontStyle = (FontStyle)1,
			fontSize = 14
		};
		GUI.Label(new Rect(20f, (float)num, 260f, 25f), "PATROL SYSTEM", val);
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Points: {patrolPoints.Count}");
		num += 25;
		if (GUI.Button(new Rect(20f, (float)num, 120f, 35f), "SAVE"))
		{
			SavePatrolPoints();
		}
		if (GUI.Button(new Rect(160f, (float)num, 120f, 35f), "LOAD"))
		{
			LoadPatrolPoints();
		}
		num += 45;
		if (GUI.Button(new Rect(20f, (float)num, 260f, 40f), "ADD CURRENT POSITION"))
		{
			GameObject player = GetPlayer();
			if ((Object)(object)player != (Object)null)
			{
				patrolPoints.Add(player.transform.position);
				MelonLogger.Msg("Added patrol point at current position.");
			}
		}
		num += 50;
		if (GUI.Button(new Rect(20f, (float)num, 260f, 35f), "CLEAR ALL"))
		{
			patrolPoints.Clear();
			MelonLogger.Msg("Cleared all patrol points.");
		}
		num += 45;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), $"Wait Time: {waitAtSpot:F2}s");
		num += 22;
		waitAtSpot = Mathf.Round(DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), waitAtSpot, 0.1f, 2f) * 100f) / 100f;
		num += 40;
		GUI.color = (isPatrolActive ? Color.red : Color.green);
		if (GUI.Button(new Rect(20f, (float)num, 260f, 50f), isPatrolActive ? "STOP PATROL" : "START PATROL"))
		{
			if (isPatrolActive)
			{
				isPatrolActive = false;
				if (patrolCoroutine != null)
				{
					MelonCoroutines.Stop(patrolCoroutine);
					patrolCoroutine = null;
				}
				MelonLogger.Msg("Patrol stopped.");
			}
			else
			{
				StartPatrol();
			}
		}
		GUI.color = Color.white;
		return (float)num + 60f;
	}

	private void InspectMovementComponent()
	{
		GameObject val = GameObject.Find("p_player_skeleton(Clone)");
		if ((Object)(object)val == (Object)null)
		{
			MelonLogger.Msg("Player not found!");
			return;
		}
		Component[] array = Il2CppArrayBase<Component>.op_Implicit(val.GetComponents<Component>());
		Component val2 = null;
		Component[] array2 = array;
		foreach (Component val3 in array2)
		{
			if (!((Object)(object)val3 == (Object)null))
			{
				Type il2CppType = ((Object)val3).GetIl2CppType();
				if (il2CppType != (Type)null && ((MemberInfo)il2CppType).Name == "DynamicMonoBehaviour")
				{
					val2 = val3;
					break;
				}
			}
		}
		if ((Object)(object)val2 == (Object)null)
		{
			MelonLogger.Msg("DynamicMonoBehaviour not found!");
			return;
		}
		MelonLogger.Msg("=== DynamicMonoBehaviour INSPECTION ===");
		FieldInfo[] fields = ((object)val2).GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		MelonLogger.Msg($"Total fields: {fields.Length}");
		FieldInfo[] array3 = fields;
		foreach (FieldInfo fieldInfo in array3)
		{
			try
			{
				object value = fieldInfo.GetValue(val2);
				MelonLogger.Msg($"Field: {fieldInfo.Name} = {value} ({fieldInfo.FieldType.Name})");
			}
			catch
			{
				MelonLogger.Msg("Field: " + fieldInfo.Name + " (couldn't read value)");
			}
		}
		MethodInfo[] methods = ((object)val2).GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		MelonLogger.Msg($"\nTotal methods: {methods.Length}");
		MethodInfo[] array4 = methods;
		foreach (MethodInfo methodInfo in array4)
		{
			string text = string.Join(", ", from p in methodInfo.GetParameters()
				select p.ParameterType.Name);
			MelonLogger.Msg("Method: " + methodInfo.ReturnType.Name + " " + methodInfo.Name + "(" + text + ")");
		}
		MelonLogger.Msg("=== END ===");
	}

	private string GetCustomTeleportPath()
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "custom_teleports.json");
	}

	private void SaveCustomTeleports()
	{
		try
		{
			UnifiedConfigData data = LoadOrCreateUnifiedConfig();
			PopulateAllConfigSections(data);
			SaveUnifiedConfig(data);
			MelonLogger.Msg("Custom Teleports Saved!");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Saving Teleports: " + ex.Message);
		}
	}

	private void LoadCustomTeleports()
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			UnifiedConfigData unifiedConfigData = LoadUnifiedConfig();
			if (unifiedConfigData != null)
			{
				customTeleportList.Clear();
				foreach (CustomTeleportEntry customTeleport in unifiedConfigData.CustomTeleports)
				{
					if (customTeleport != null)
					{
						customTeleportList.Add(customTeleport);
					}
				}
				MelonLogger.Msg($"Loaded {customTeleportList.Count} custom teleports.");
				return;
			}
			string customTeleportPath = GetCustomTeleportPath();
			if (!File.Exists(customTeleportPath))
			{
				return;
			}
			customTeleportList.Clear();
			string[] array = File.ReadAllLines(customTeleportPath);
			foreach (string text in array)
			{
				if (text.Contains("\"name\":"))
				{
					try
					{
						string jsonString = GetJsonString(text, "\"name\":");
						float jsonFloat = GetJsonFloat(text, "\"x\":");
						float jsonFloat2 = GetJsonFloat(text, "\"y\":");
						float jsonFloat3 = GetJsonFloat(text, "\"z\":");
						customTeleportList.Add(new CustomTeleportEntry
						{
							name = jsonString,
							position = new Vector3(jsonFloat, jsonFloat2, jsonFloat3)
						});
					}
					catch
					{
					}
				}
			}
			MelonLogger.Msg($"Loaded {customTeleportList.Count} custom teleports.");
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("Error Loading Teleports: " + ex.Message);
		}
	}

	private string GetJsonString(string line, string key)
	{
		int num = line.IndexOf(key);
		if (num == -1)
		{
			return "Unknown";
		}
		num += key.Length;
		int num2 = line.IndexOf("\"", num);
		if (num2 == -1)
		{
			return "Unknown";
		}
		int num3 = line.IndexOf("\"", num2 + 1);
		if (num3 == -1)
		{
			return "Unknown";
		}
		return line.Substring(num2 + 1, num3 - num2 - 1);
	}

	private float GetJsonFloat(string line, string key)
	{
		int num = line.IndexOf(key);
		if (num == -1)
		{
			return 0f;
		}
		for (num += key.Length; num < line.Length && (line[num] == ' ' || line[num] == ':'); num++)
		{
		}
		int i;
		for (i = num; i < line.Length && line[i] != ',' && line[i] != '}'; i++)
		{
		}
		if (float.TryParse(line.Substring(num, i - num).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return 0f;
	}

	public override void OnDeinitializeMelon()
	{
		if (eventSystemBlockedByMenu)
		{
			EventSystem val = (((Object)(object)blockedEventSystem != (Object)null) ? blockedEventSystem : EventSystem.current);
			if ((Object)(object)val != (Object)null)
			{
				((Behaviour)val).enabled = eventSystemPrevEnabled;
			}
			eventSystemBlockedByMenu = false;
			blockedEventSystem = null;
		}
		if (patrolCoroutine != null)
		{
			MelonCoroutines.Stop(patrolCoroutine);
			patrolCoroutine = null;
		}
		isPatrolActive = false;
		foreach (Texture2D themeTexture in themeTextures)
		{
			if ((Object)(object)themeTexture != (Object)null)
			{
				Object.Destroy((Object)(object)themeTexture);
			}
		}
		themeTextures.Clear();
		themeInitialized = false;
	}

	private bool IsDurabilityToastMessage(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return false;
		}
		string text = message.Trim();
		if (text.IndexOf("Tool durability depleted", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return text.IndexOf("Scanner Durability low", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private bool CheckForDurabilityNotification()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/ToastPanel(Clone)/toasts@t/ToastTextWidget(Clone)/AniRoot@ani/root_visible@go/root_visible/value@txt");
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Text component = val.GetComponent<Text>();
				if ((Object)(object)component != (Object)null && IsDurabilityToastMessage(component.text))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool CheckForEnergyNotification()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/ToastPanel(Clone)/toasts@t/ToastTextWidget(Clone)/AniRoot@ani/root_visible@go/root_visible/value@txt");
			if ((Object)(object)val != (Object)null && val.activeInHierarchy)
			{
				Text component = val.GetComponent<Text>();
				if ((Object)(object)component != (Object)null && !string.IsNullOrEmpty(component.text))
				{
					string text = component.text.Trim();
					if (text.Contains("Energy low") && text.Contains("Eat something"))
					{
						return true;
					}
					if (text.StartsWith("Energy low") && text.IndexOf("Eat") >= 0)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public void OnToastDetected(string msg)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (string.IsNullOrEmpty(msg))
			{
				return;
			}
			string text = msg.Trim();
			if (text == lastDetectedToast)
			{
				return;
			}
			lastDetectedToast = text;
			if (IsDurabilityToastMessage(text))
			{
				if (!isRepairing && !isAutoEating)
				{
					MelonLogger.Msg("[AutoRepair] Durability toast requested StartRepair (hook)");
					lastStartWasAutoRepair = true;
					StartRepair();
					resourceRepairPauseUntil = Time.time + resourceAutoRepairPauseSeconds;
					AddMenuNotification($"Auto Repair triggered by durability notification — pausing farm for {resourceAutoRepairPauseSeconds:F0}s", new Color(0.45f, 1f, 0.55f));
				}
			}
			else if (text.IndexOf("Energy low", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("Eat", StringComparison.OrdinalIgnoreCase) >= 0 && !isRepairing && !isAutoEating)
			{
				MelonLogger.Msg("[AutoEat] Energy toast requested StartAutoEat (hook)");
				StartAutoEat();
				resourceRepairPauseUntil = Time.time + resourceAutoRepairPauseSeconds;
				AddMenuNotification($"Auto Eat triggered by energy low toast ({autoEatFoodOptions[autoEatFoodType]}) — pausing farm for {resourceAutoRepairPauseSeconds:F0}s", new Color(0.45f, 1f, 0.55f));
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[OnToastDetected] Error: " + ex.Message);
		}
	}

	private void CheckToastPanel()
	{
		if (Time.unscaledTime - lastToastCheckAt < 0.25f)
		{
			return;
		}
		lastToastCheckAt = Time.unscaledTime;
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/Tip/TipPanel(Clone)/ToastPanel(Clone)/toasts@t");
			if ((Object)(object)val == (Object)null)
			{
				cachedToastTextObj = null;
				return;
			}
			int childCount = val.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = val.transform.GetChild(i);
				if ((Object)(object)child == (Object)null || !((Component)child).gameObject.activeInHierarchy)
				{
					continue;
				}
				Transform val2 = child.Find("AniRoot@ani/root_visible@go/root_visible/value@txt");
				if ((Object)(object)val2 == (Object)null)
				{
					continue;
				}
				GameObject gameObject = ((Component)val2).gameObject;
				if ((Object)(object)gameObject == (Object)null || !gameObject.activeInHierarchy)
				{
					continue;
				}
				string text = null;
				Text component = gameObject.GetComponent<Text>();
				if ((Object)(object)component != (Object)null)
				{
					text = component.text;
				}
				else
				{
					foreach (Component component2 in gameObject.GetComponents<Component>())
					{
						if ((Object)(object)component2 == (Object)null)
						{
							continue;
						}
						try
						{
							Type il2CppType = ((Object)component2).GetIl2CppType();
							if (il2CppType != (Type)null && ((MemberInfo)il2CppType).Name == "XDText")
							{
								PropertyInfo property = il2CppType.GetProperty("text");
								if (property != (PropertyInfo)null)
								{
									Object value = property.GetValue((Object)(object)component2);
									text = ((value != null) ? value.ToString() : null);
									break;
								}
							}
						}
						catch
						{
						}
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = text.Trim();
					if (text2 != lastDetectedToast)
					{
						lastDetectedToast = text2;
						OnToastDetected(text2);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Msg("[CheckToastPanel] error: " + ex.Message);
		}
	}

	private float GetCurrentEnergy()
	{
		try
		{
			string text = TryGetCurrentEnergyText();
			if (!string.IsNullOrEmpty(text) && text.Contains("/"))
			{
				string[] array = text.Split('/');
				if (array.Length >= 2)
				{
					string s = new string(array[0].Where((char c) => char.IsDigit(c) || c == '.' || c == '-').ToArray());
					string s2 = new string(array[1].Where((char c) => char.IsDigit(c) || c == '.' || c == '-').ToArray());
					if (float.TryParse(s, out var result) && float.TryParse(s2, out var result2) && result2 > 0f)
					{
						float result3 = (lastKnownEnergyRatio = result / result2);
						lastKnownEnergyDisplay = text.Trim();
						return result3;
					}
				}
			}
		}
		catch
		{
		}
		return lastKnownEnergyRatio;
	}

	private string GetCurrentEnergyDisplay()
	{
		try
		{
			string text = TryGetCurrentEnergyText();
			if (!string.IsNullOrEmpty(text))
			{
				lastKnownEnergyDisplay = text.Trim();
				return lastKnownEnergyDisplay;
			}
		}
		catch
		{
		}
		return lastKnownEnergyDisplay;
	}

	private string TryReadUiTextValue(GameObject target)
	{
		if ((Object)(object)target == (Object)null)
		{
			return null;
		}
		try
		{
			Text component = target.GetComponent<Text>();
			if ((Object)(object)component != (Object)null && !string.IsNullOrEmpty(component.text))
			{
				return component.text;
			}
			foreach (Component component2 in target.GetComponents<Component>())
			{
				if ((Object)(object)component2 == (Object)null)
				{
					continue;
				}
				try
				{
					Type il2CppType = ((Object)component2).GetIl2CppType();
					if (il2CppType == (Type)null || !(((MemberInfo)il2CppType).Name == "XDText"))
					{
						continue;
					}
					PropertyInfo property = il2CppType.GetProperty("text");
					if (!(property != (PropertyInfo)null))
					{
						continue;
					}
					Object value = property.GetValue((Object)(object)component2);
					if (value != null)
					{
						string text = value.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private string TryGetCurrentEnergyText()
	{
		try
		{
			string[] array = new string[4] { "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt", "GameApp/startup_root(Clone)/XDUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_progress@txt", "GameApp/startup_root(Clone)/XDRUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_more@slider/energy_progress@txt", "GameApp/startup_root(Clone)/XDRUIRoot/Status/StatusPanel(Clone)/AniRoot@ani@queueanimation/top_left_layout@go/energy_bar@go@w/root/energy_progress@go/energy_progress@txt" };
			for (int i = 0; i < array.Length; i++)
			{
				GameObject val = GameObject.Find(array[i]);
				if ((Object)(object)val == (Object)null || !val.activeInHierarchy)
				{
					continue;
				}
				string text = TryReadUiTextValue(val);
				if (string.IsNullOrEmpty(text) || !text.Contains("/"))
				{
					continue;
				}
				lastKnownEnergyDisplay = text.Trim();
				string[] array2 = lastKnownEnergyDisplay.Split('/');
				if (array2.Length >= 2)
				{
					string s = new string(array2[0].Where((char c) => char.IsDigit(c) || c == '.' || c == '-').ToArray());
					string s2 = new string(array2[1].Where((char c) => char.IsDigit(c) || c == '.' || c == '-').ToArray());
					if (float.TryParse(s, out var result) && float.TryParse(s2, out var result2) && result2 > 0f)
					{
						lastKnownEnergyRatio = result / result2;
					}
				}
				return lastKnownEnergyDisplay;
			}
		}
		catch
		{
		}
		return null;
	}

	private bool IsEnergyLow()
	{
		return GetCurrentEnergy() < 0.95f;
	}

	private bool IsEnergyFull()
	{
		return GetCurrentEnergy() >= 1f;
	}

	private void UpdateIdDisplay()
	{
		try
		{
			GameObject val = GameObject.Find("GameApp/startup_root(Clone)/XDUIRoot/TEST_INDEX");
			if (!((Object)(object)val != (Object)null) || !val.activeInHierarchy)
			{
				return;
			}
			Text component = val.GetComponent<Text>();
			if (!((Object)(object)component != (Object)null))
			{
				return;
			}
			string text = component.text;
			if (hideIdEnabled && text.Contains("ID:"))
			{
				string[] array = text.Split(new string[1] { "     " }, StringSplitOptions.None);
				string text2 = "";
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					if (!text3.StartsWith("ID:"))
					{
						if (text2 != "")
						{
							text2 += "     ";
						}
						text2 += text3;
					}
				}
				if (text2 != text)
				{
					component.text = text2;
				}
			}
			else if (!hideIdEnabled)
			{
				text.Contains("ID:");
			}
		}
		catch
		{
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string lpModuleName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

	private void SetAuraFarmEnabled(bool enabled)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (auraFarmEnabled != enabled)
		{
			auraFarmEnabled = enabled;
			auraFarmMode = AuraFarmMode.BushOnly;
			auraEnabledAt = Time.unscaledTime;
			auraLastScanAt = 0f;
			auraNextTickAt = Time.unscaledTime;
			auraLastTargetCount = 0;
			auraTotalTreeHits = 0;
			auraTotalStoneHits = 0;
			auraTotalBushPicks = 0;
			auraLastDetectedResourceNetId = 0u;
			auraLastDetectedOwnerNetId = 0u;
			auraLastDetectedTargetNetId = 0uL;
			auraLastError = string.Empty;
			auraOwnerTargetBuffer.Clear();
			auraTargetInfoByOwnerId.Clear();
			auraNextAllowedByOwnerId.Clear();
			if (enabled)
			{
				bool flag = ResolveAuraFarmRuntimeMethods();
				AddMenuNotification(flag ? "Aura Farm enabled" : "Aura Farm enabled, resolver incomplete", flag ? new Color(0.45f, 1f, 0.55f) : new Color(1f, 0.75f, 0.45f));
			}
			else
			{
				AddMenuNotification("Aura Farm disabled", new Color(1f, 0.55f, 0.55f));
			}
		}
	}

	private void UpdateAuraFarm()
	{
		if (!auraFarmEnabled || (autoFarmActive && farmState != AutoFarmState.Collecting))
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if ((!(auraEnableWarmup > 0f) || !(unscaledTime - auraEnabledAt < auraEnableWarmup)) && !(unscaledTime < auraNextTickAt))
		{
			auraNextTickAt = unscaledTime + auraScanInterval;
			auraLastScanAt = unscaledTime;
			if (ResolveAuraFarmRuntimeMethods())
			{
				RunAuraFarmTick();
				CleanupAuraCooldownMap(unscaledTime);
			}
		}
	}

	private void RunAuraFarmTick()
	{
		if (!CollectAuraOwnerTargets(auraOwnerTargetBuffer))
		{
			auraLastTargetCount = 0;
			return;
		}
		auraLastTargetCount = auraOwnerTargetBuffer.Count;
		float unscaledTime = Time.unscaledTime;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (uint item in auraOwnerTargetBuffer)
		{
			if (auraNextAllowedByOwnerId.TryGetValue(item, out var value) && unscaledTime < value)
			{
				continue;
			}
			bool flag = false;
			AuraTargetInfo auraTargetInfo = GetAuraTargetInfo(item);
			uint ownerNetId = ((auraTargetInfo != null && auraTargetInfo.ResourceNetId != 0) ? auraTargetInfo.ResourceNetId : item);
			AuraTargetKind auraTargetKind = ((auraTargetInfo != null && auraTargetInfo.Kind != AuraTargetKind.Unknown) ? auraTargetInfo.Kind : GetAuraTargetKind(item));
			switch (auraTargetKind)
			{
			case AuraTargetKind.Tree:
				if (auraFarmMode != AuraFarmMode.BushOnly && InvokeAuraAttackTree(ownerNetId, isCombo: false))
				{
					flag = true;
					num++;
				}
				break;
			case AuraTargetKind.Stone:
				if (auraFarmMode != AuraFarmMode.BushOnly && InvokeAuraHitStone(ownerNetId, isCombo: false))
				{
					flag = true;
					num2++;
				}
				break;
			case AuraTargetKind.Bush:
				if (auraFarmMode != AuraFarmMode.TreeOnly && InvokeAuraPickBush(ownerNetId))
				{
					flag = true;
					num3++;
				}
				break;
			default:
				if (auraFarmMode != AuraFarmMode.BushOnly && InvokeAuraAttackTree(ownerNetId, isCombo: false))
				{
					flag = true;
				}
				if (auraFarmMode != AuraFarmMode.TreeOnly && InvokeAuraPickBush(ownerNetId))
				{
					flag = true;
				}
				break;
			}
			if (flag)
			{
				StampAuraFallbackNodeCooldown(item, auraTargetKind);
				auraNextAllowedByOwnerId[item] = unscaledTime + auraPerTargetCooldown;
			}
		}
		auraTotalTreeHits += num;
		auraTotalStoneHits += num2;
		auraTotalBushPicks += num3;
		if (auraFarmDebugLogs && (num > 0 || num2 > 0 || num3 > 0))
		{
			MelonLogger.Msg("[AuraFarm] Targets=" + auraLastTargetCount + " TreeHits=" + num + " StoneHits=" + num2 + " BushPicks=" + num3);
		}
	}

	private void CleanupAuraCooldownMap(float now)
	{
		if (auraNextAllowedByOwnerId.Count == 0)
		{
			return;
		}
		List<uint> list = null;
		foreach (KeyValuePair<uint, float> item in auraNextAllowedByOwnerId)
		{
			if (item.Value + 2f < now)
			{
				if (list == null)
				{
					list = new List<uint>();
				}
				list.Add(item.Key);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				auraNextAllowedByOwnerId.Remove(list[i]);
			}
		}
	}

	private void StampAuraFallbackNodeCooldown(uint ownerNetId, AuraTargetKind targetKind)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		object obj = TryGetAuraOwnerEntity(ownerNetId);
		if (obj == null || !TryGetAuraEntityPosition(obj, out var position))
		{
			return;
		}
		float bestSqr = 25f;
		int bestIndex = -1;
		float bestDuration = 0f;
		string bestLabel = string.Empty;
		Dictionary<int, float> bestCooldowns = null;
		Dictionary<int, float> bestHideUntil = null;
		if (targetKind == AuraTargetKind.Tree || targetKind == AuraTargetKind.Unknown)
		{
			TrySelectAuraCooldownStamp(position, TreePositions, treeCooldowns_res, treeHideUntil_res, treeCooldownDuration_res, "Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
			TrySelectAuraCooldownStamp(position, RareTreePositions, rareTreeCooldowns_res, rareTreeHideUntil_res, rareTreeCooldownDuration_res, "Rare Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
			TrySelectAuraCooldownStamp(position, AppleTreePositions, appleTreeCooldowns_res, appleTreeHideUntil_res, appleTreeCooldownDuration_res, "Apple Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
			TrySelectAuraCooldownStamp(position, OrangeTreePositions, orangeTreeCooldowns_res, orangeTreeHideUntil_res, orangeTreeCooldownDuration_res, "Mandarin Tree", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		}
		if (targetKind == AuraTargetKind.Stone || targetKind == AuraTargetKind.Unknown)
		{
			TrySelectAuraCooldownStamp(position, RockPositions, rockCooldowns, rockHideUntil, rockCooldownDuration, "Stone", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
			TrySelectAuraCooldownStamp(position, OrePositions, oreCooldowns, oreHideUntil, oreCooldownDuration, "Ore", ref bestSqr, ref bestIndex, ref bestDuration, ref bestLabel, ref bestCooldowns, ref bestHideUntil);
		}
		if (bestCooldowns != null && bestHideUntil != null && bestIndex >= 0)
		{
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime + Math.Max(1f, bestDuration);
			float value = unscaledTime + 10f;
			if (!bestCooldowns.TryGetValue(bestIndex, out var value2) || value2 < num)
			{
				bestCooldowns[bestIndex] = num;
			}
			bestHideUntil[bestIndex] = value;
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Fallback cooldown stamped: " + bestLabel + " #" + bestIndex + " (" + Math.Max(1f, bestDuration).ToString("F1") + "s)");
			}
		}
	}

	private void TrySelectAuraCooldownStamp(Vector3 entityPosition, Vector3[] candidates, Dictionary<int, float> cooldowns, Dictionary<int, float> hideUntil, float duration, string label, ref float bestSqr, ref int bestIndex, ref float bestDuration, ref string bestLabel, ref Dictionary<int, float> bestCooldowns, ref Dictionary<int, float> bestHideUntil)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int num = FindClosestItemIndexLocal(entityPosition, candidates);
		if (num >= 0)
		{
			Vector3 val = candidates[num] - entityPosition;
			float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
			if (!(sqrMagnitude >= bestSqr))
			{
				bestSqr = sqrMagnitude;
				bestIndex = num;
				bestDuration = duration;
				bestLabel = label;
				bestCooldowns = cooldowns;
				bestHideUntil = hideUntil;
			}
		}
	}

	private bool ResolveAuraFarmRuntimeMethods()
	{
		if (auraFarmMethodsReady)
		{
			return true;
		}
		try
		{
			auraLastError = string.Empty;
			if (auraResourceProtocolManagerType == null)
			{
				auraResourceProtocolManagerType = FindTypeByName("XDTDataAndProtocol.ProtocolService.Resource.ResourceProtocolManager", "XDTDataAndProtocol.ProtocolService.Resource", "ResourceProtocolManager");
				if (auraResourceProtocolManagerType == null)
				{
					auraResourceProtocolManagerType = FindTypeBySignature("ResourceProtocolManager", "XDTDataAndProtocol", requireResourceMethods: true, requireInteractMembers: false);
				}
			}
			if (auraInteractSystemType == null)
			{
				auraInteractSystemType = FindTypeByName("XDTLevelAndEntity.BaseSystem.InteractSystem.InteractSystem", "XDTLevelAndEntity.BaseSystem.InteractSystem", "InteractSystem");
				if (auraInteractSystemType == null)
				{
					auraInteractSystemType = FindTypeBySignature("InteractSystem", "XDTLevelAndEntity", requireResourceMethods: false, requireInteractMembers: true);
				}
			}
			if (auraEntityHelperType == null)
			{
				auraEntityHelperType = FindTypeByName("XDTLevelAndEntity.Utils.EntityHelper", "XDTLevelAndEntity.Utils", "EntityHelper");
				if (auraEntityHelperType == null)
				{
					auraEntityHelperType = FindTypeBySignature("EntityHelper", "XDTLevelAndEntity", requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraEntityUtilType == null)
			{
				auraEntityUtilType = FindTypeByName("XDTLevelAndEntity.BaseSystem.EntitiesManager.EntityUtil", "XDTLevelAndEntity.BaseSystem.EntitiesManager", "EntityUtil");
				if (auraEntityUtilType == null)
				{
					auraEntityUtilType = FindTypeBySignature("EntityUtil", "XDTLevelAndEntity", requireResourceMethods: false, requireInteractMembers: false);
				}
				if (auraEntityUtilType == null)
				{
					auraEntityUtilType = FindTypeBySignature("EntityUtil", null, requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraEntitiesType == null)
			{
				auraEntitiesType = FindTypeByName("XDTLevelAndEntity.BaseSystem.EntitiesManager.Entities", "XDTLevelAndEntity.BaseSystem.EntitiesManager", "Entities");
				if (auraEntitiesType == null)
				{
					auraEntitiesType = FindTypeBySignature("Entities", "XDTLevelAndEntity", requireResourceMethods: false, requireInteractMembers: false);
				}
				if (auraEntitiesType == null)
				{
					auraEntitiesType = FindTypeBySignature("Entities", null, requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraAxeCheckerType == null)
			{
				auraAxeCheckerType = FindTypeByName("XDTLevelAndEntity.Gameplay.Component.Equip.AxeChecker", "XDTLevelAndEntity.Gameplay.Component.Equip", "AxeChecker");
				if (auraAxeCheckerType == null)
				{
					auraAxeCheckerType = FindTypeBySignature("AxeChecker", "XDTLevelAndEntity", requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraSelectPriorityInfoType == null)
			{
				auraSelectPriorityInfoType = FindTypeByName("XDTLevelAndEntity.BaseSystem.InteractSystem.SelectPriorityInfo", "XDTLevelAndEntity.BaseSystem.InteractSystem", "SelectPriorityInfo");
				if (auraSelectPriorityInfoType == null)
				{
					auraSelectPriorityInfoType = FindTypeBySignature("SelectPriorityInfo", "XDTLevelAndEntity", requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraLevelObjectManagerType == null)
			{
				auraLevelObjectManagerType = FindTypeByName("ScriptsRefactory.LevelAndEntity.LevelObjectManager", "ScriptsRefactory.LevelAndEntity", "LevelObjectManager");
				if (auraLevelObjectManagerType == null)
				{
					auraLevelObjectManagerType = FindTypeBySignature("LevelObjectManager", null, requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraLevelObjectTagType == null)
			{
				auraLevelObjectTagType = FindTypeByName("EcsClient.XDT.Scene.Shared.Data.SharedData.LevelObjectTag", "EcsClient.XDT.Scene.Shared.Data.SharedData", "LevelObjectTag");
				if (auraLevelObjectTagType == null)
				{
					auraLevelObjectTagType = FindTypeBySignature("LevelObjectTag", null, requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraCylinderType == null)
			{
				auraCylinderType = FindTypeByName("XDTGame.Core.SceneQuery.Cylinder", "XDTGame.Core.SceneQuery", "Cylinder");
				if (auraCylinderType == null)
				{
					auraCylinderType = FindTypeByName("XDT.Physics.Cylinder", "XDT.Physics", "Cylinder");
				}
				if (auraCylinderType == null)
				{
					auraCylinderType = FindTypeBySignature("Cylinder", null, requireResourceMethods: false, requireInteractMembers: false);
				}
			}
			if (auraCollectableObjectComponentType == null)
			{
				auraCollectableObjectComponentType = FindTypeByName("XDTLevelAndEntity.Gameplay.Component.Gather.CollectableObjectComponent", "XDTLevelAndEntity.Gameplay.Component.Gather", "CollectableObjectComponent");
			}
			if (auraCollectableBushComponentType == null)
			{
				auraCollectableBushComponentType = FindTypeByName("XDTLevelAndEntity.Gameplay.Component.Gather.CollectableBushComponent", "XDTLevelAndEntity.Gameplay.Component.Gather", "CollectableBushComponent");
			}
			if (auraDynamicBushComponentType == null)
			{
				auraDynamicBushComponentType = FindTypeByName("XDTLevelAndEntity.Gameplay.Component.Gather.DynamicBushComponent", "XDTLevelAndEntity.Gameplay.Component.Gather", "DynamicBushComponent");
			}
			if (auraResourceProtocolManagerType != null)
			{
				if (auraSendPickBushMethod == null)
				{
					auraSendPickBushMethod = GetMethodQuiet(auraResourceProtocolManagerType, "SendPickBushCommand", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[1] { typeof(uint) });
				}
				if (auraSendAttackTreeMethod == null)
				{
					auraSendAttackTreeMethod = GetMethodQuiet(auraResourceProtocolManagerType, "SendAttackTreeCommand", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[2]
					{
						typeof(uint),
						typeof(bool)
					});
				}
				if (auraSendHitStoneMethod == null)
				{
					auraSendHitStoneMethod = GetMethodQuiet(auraResourceProtocolManagerType, "SendHitStoneCommand", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[2]
					{
						typeof(uint),
						typeof(bool)
					});
				}
			}
			if (auraInteractSystemType != null)
			{
				if (auraInteractSystemGetInstanceMethod == null)
				{
					auraInteractSystemGetInstanceMethod = GetMethodQuiet(auraInteractSystemType, "get_Instance", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
					if (auraInteractSystemGetInstanceMethod == null)
					{
						PropertyInfo propertyQuiet = GetPropertyQuiet(auraInteractSystemType, "Instance");
						if (propertyQuiet != null)
						{
							auraInteractSystemGetInstanceMethod = propertyQuiet.GetGetMethod(nonPublic: true);
						}
					}
					if (auraInteractSystemGetInstanceMethod == null)
					{
						auraInteractSystemGetInstanceMethod = GetMethodQuiet(auraInteractSystemType, "GetInstance", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes) ?? GetMethodQuiet(auraInteractSystemType, "get_Singleton", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
					}
				}
				if (auraInteractSystemInstanceField == null)
				{
					auraInteractSystemInstanceField = GetFieldQuiet(auraInteractSystemType, "Instance") ?? GetFieldQuiet(auraInteractSystemType, "_instance") ?? GetFieldQuiet(auraInteractSystemType, "instance");
				}
				if (auraInteractSystemCurrentTargetField == null)
				{
					auraInteractSystemCurrentTargetField = GetFieldQuiet(auraInteractSystemType, "_currentSelectTarget");
				}
				if (auraInteractSystemFocusLevelObjectsField == null)
				{
					auraInteractSystemFocusLevelObjectsField = GetFieldQuiet(auraInteractSystemType, "_focusLevelObjects");
				}
				if (auraInteractSystemSelectedField == null)
				{
					auraInteractSystemSelectedField = GetFieldQuiet(auraInteractSystemType, "_selected");
				}
				if (auraInteractSystemInteractCylinderField == null)
				{
					auraInteractSystemInteractCylinderField = GetFieldQuiet(auraInteractSystemType, "interactCylinder");
				}
				if (auraInteractSystemGetTargetListMethod == null)
				{
					auraInteractSystemGetTargetListMethod = GetMethodByNameAndParamCountQuiet(auraInteractSystemType, "GetInteractTargetList", 1);
				}
				if (auraInteractSystemGetPlayerMethod == null)
				{
					auraInteractSystemGetPlayerMethod = GetMethodQuiet(auraInteractSystemType, "get_player", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes) ?? GetMethodQuiet(auraInteractSystemType, "GetPlayer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
				}
				if (auraInteractSystemCurrentTargetProperty == null)
				{
					auraInteractSystemCurrentTargetProperty = GetPropertyQuiet(auraInteractSystemType, "CurrentSelectTarget") ?? GetPropertyQuiet(auraInteractSystemType, "currentSelectTarget");
				}
				if (auraInteractSystemFocusLevelObjectsProperty == null)
				{
					auraInteractSystemFocusLevelObjectsProperty = GetPropertyQuiet(auraInteractSystemType, "FocusLevelObjects") ?? GetPropertyQuiet(auraInteractSystemType, "focusLevelObjects");
				}
				if (auraInteractSystemSelectedProperty == null)
				{
					auraInteractSystemSelectedProperty = GetPropertyQuiet(auraInteractSystemType, "Selected") ?? GetPropertyQuiet(auraInteractSystemType, "selected");
				}
				if (auraInteractSystemInteractCylinderProperty == null)
				{
					auraInteractSystemInteractCylinderProperty = GetPropertyQuiet(auraInteractSystemType, "interactCylinder") ?? GetPropertyQuiet(auraInteractSystemType, "InteractCylinder");
				}
				if (auraInteractSystemPlayerProperty == null)
				{
					auraInteractSystemPlayerProperty = GetPropertyQuiet(auraInteractSystemType, "player") ?? GetPropertyQuiet(auraInteractSystemType, "Player");
				}
				RefreshAuraInteractCandidateMembers();
			}
			if (auraAxeCheckerType != null)
			{
				if (auraAxeCheckerInstanceField == null)
				{
					auraAxeCheckerInstanceField = GetFieldQuiet(auraAxeCheckerType, "Instance");
				}
				if (auraAxeCheckerInstanceProperty == null)
				{
					auraAxeCheckerInstanceProperty = GetPropertyQuiet(auraAxeCheckerType, "Instance");
				}
				if (auraAxeCheckerPhysicalSelectMethod == null)
				{
					auraAxeCheckerPhysicalSelectMethod = GetMethodByNameAndParamCountQuiet(auraAxeCheckerType, "PhysicalSelect", 3);
				}
			}
			if (auraEntityHelperType != null)
			{
				if (auraEntityHelperGetTargetListMethod == null)
				{
					auraEntityHelperGetTargetListMethod = GetMethodByNameAndParamCountQuiet(auraEntityHelperType, "GetPlayerInteractTargetList", 1);
				}
				if (auraEntityHelperGetLevelObjectOwnerMethod == null)
				{
					auraEntityHelperGetLevelObjectOwnerMethod = GetMethodByNameAndParamCountQuiet(auraEntityHelperType, "GetLevelObjectOwner", 1);
				}
				if (auraEntityHelperGetLevelObjectMethod == null)
				{
					auraEntityHelperGetLevelObjectMethod = GetMethodByNameAndParamCountQuiet(auraEntityHelperType, "GetLevelObject", 1);
				}
			}
			if (auraEntityUtilType != null && auraEntityUtilGetEntityMethod == null)
			{
				auraEntityUtilGetEntityMethod = GetMethodQuiet(auraEntityUtilType, "GetEntity", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[1] { typeof(uint) });
			}
			if (auraEntityUtilType != null && auraEntityUtilGetSelfPlayerEntityMethod == null)
			{
				auraEntityUtilGetSelfPlayerEntityMethod = GetMethodQuiet(auraEntityUtilType, "GetSelfPlayerEntity", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
			}
			if (auraEntityUtilType != null && auraEntityUtilGetLevelObjectMethod == null)
			{
				auraEntityUtilGetLevelObjectMethod = GetMethodByNameAndParamCountQuiet(auraEntityUtilType, "GetLevelObject", 1);
			}
			if (auraEntitiesType != null && auraEntitiesSphereQueryEntitiesMethod == null)
			{
				auraEntitiesSphereQueryEntitiesMethod = GetMethodByNameAndParamCountQuiet(auraEntitiesType, "SphereQueryEntities", 3);
			}
			if (auraLevelObjectManagerType != null)
			{
				if (auraLevelObjectManagerInstanceProperty == null)
				{
					auraLevelObjectManagerInstanceProperty = GetPropertyQuiet(auraLevelObjectManagerType, "Instance");
				}
				if (auraLevelObjectManagerCylinderOverlapNonAllocMethod == null)
				{
					auraLevelObjectManagerCylinderOverlapNonAllocMethod = GetMethodByNameAndParamCountQuiet(auraLevelObjectManagerType, "CylinderOverlapNonAlloc", 5);
				}
			}
			Type type = null;
			if (auraEntityUtilGetEntityMethod != null)
			{
				type = auraEntityUtilGetEntityMethod.ReturnType;
			}
			else if (auraEntityUtilGetSelfPlayerEntityMethod != null)
			{
				type = auraEntityUtilGetSelfPlayerEntityMethod.ReturnType;
			}
			if (type != null)
			{
				if (auraEntityNetIdField == null)
				{
					auraEntityNetIdField = GetFieldQuiet(type, "netId");
				}
				if (auraEntityNetIdProperty == null)
				{
					auraEntityNetIdProperty = GetPropertyQuiet(type, "netId") ?? GetPropertyQuiet(type, "NetId");
				}
				if (auraEntityPositionField == null)
				{
					auraEntityPositionField = GetFieldQuiet(type, "position");
				}
				if (auraEntityPositionProperty == null)
				{
					auraEntityPositionProperty = GetPropertyQuiet(type, "position") ?? GetPropertyQuiet(type, "Position");
				}
				if (auraEntityRotationField == null)
				{
					auraEntityRotationField = GetFieldQuiet(type, "rotation");
				}
				if (auraEntityRotationProperty == null)
				{
					auraEntityRotationProperty = GetPropertyQuiet(type, "rotation") ?? GetPropertyQuiet(type, "Rotation");
				}
			}
			Type type2 = null;
			if (auraEntityUtilGetLevelObjectMethod != null)
			{
				type2 = auraEntityUtilGetLevelObjectMethod.ReturnType;
			}
			else if (auraEntityHelperGetLevelObjectMethod != null)
			{
				type2 = auraEntityHelperGetLevelObjectMethod.ReturnType;
			}
			if (type2 != null)
			{
				if (auraLevelObjectNetIdField == null)
				{
					auraLevelObjectNetIdField = GetFieldQuiet(type2, "netId");
				}
				if (auraLevelObjectNetIdProperty == null)
				{
					auraLevelObjectNetIdProperty = GetPropertyQuiet(type2, "netId") ?? GetPropertyQuiet(type2, "NetId");
				}
				if (auraLevelObjectOwnerNetIdField == null)
				{
					auraLevelObjectOwnerNetIdField = GetFieldQuiet(type2, "ownerNetId");
				}
				if (auraLevelObjectOwnerNetIdProperty == null)
				{
					auraLevelObjectOwnerNetIdProperty = GetPropertyQuiet(type2, "ownerNetId") ?? GetPropertyQuiet(type2, "OwnerNetId");
				}
				if (auraLevelObjectResourceIdField == null)
				{
					auraLevelObjectResourceIdField = GetFieldQuiet(type2, "resourceID") ?? GetFieldQuiet(type2, "_resourceID");
				}
				if (auraLevelObjectResourceIdProperty == null)
				{
					auraLevelObjectResourceIdProperty = GetPropertyQuiet(type2, "resourceID") ?? GetPropertyQuiet(type2, "ResourceID");
				}
			}
			if (auraCylinderType != null)
			{
				if (auraCylinderCenterField == null)
				{
					auraCylinderCenterField = GetFieldQuiet(auraCylinderType, "Center");
				}
				if (auraCylinderCenterProperty == null)
				{
					auraCylinderCenterProperty = GetPropertyQuiet(auraCylinderType, "Center") ?? GetPropertyQuiet(auraCylinderType, "center");
				}
				if (auraCylinderRadiusField == null)
				{
					auraCylinderRadiusField = GetFieldQuiet(auraCylinderType, "Radius");
				}
				if (auraCylinderRadiusProperty == null)
				{
					auraCylinderRadiusProperty = GetPropertyQuiet(auraCylinderType, "Radius") ?? GetPropertyQuiet(auraCylinderType, "radius");
				}
				if (auraCylinderHeightField == null)
				{
					auraCylinderHeightField = GetFieldQuiet(auraCylinderType, "Height");
				}
				if (auraCylinderHeightProperty == null)
				{
					auraCylinderHeightProperty = GetPropertyQuiet(auraCylinderType, "Height") ?? GetPropertyQuiet(auraCylinderType, "height");
				}
			}
			if (auraSelectPriorityInfoType != null)
			{
				if (auraSelectPriorityInfoShapeField == null)
				{
					auraSelectPriorityInfoShapeField = GetFieldQuiet(auraSelectPriorityInfoType, "shape");
				}
				if (auraSelectPriorityInfoShapeProperty == null)
				{
					auraSelectPriorityInfoShapeProperty = GetPropertyQuiet(auraSelectPriorityInfoType, "shape") ?? GetPropertyQuiet(auraSelectPriorityInfoType, "Shape");
				}
			}
			if (auraCollectableObjectComponentType != null)
			{
				if (auraCollectableObjectResTypeField == null)
				{
					auraCollectableObjectResTypeField = GetFieldQuiet(auraCollectableObjectComponentType, "resType");
				}
				if (auraCollectableObjectResTypeProperty == null)
				{
					auraCollectableObjectResTypeProperty = GetPropertyQuiet(auraCollectableObjectComponentType, "resType") ?? GetPropertyQuiet(auraCollectableObjectComponentType, "ResType");
				}
			}
			ResolveAuraFarmRuntimeMethodsViaMono();
			bool flag = auraSendPickBushMethod != null || auraSendAttackTreeMethod != null || auraSendHitStoneMethod != null || auraMonoSendPickBushMethodPtr != IntPtr.Zero || auraMonoSendAttackTreeMethodPtr != IntPtr.Zero || auraMonoSendHitStoneMethodPtr != IntPtr.Zero;
			bool flag2 = auraInteractSystemGetInstanceMethod != null || auraInteractSystemInstanceField != null || auraMonoInteractGetInstanceMethodPtr != IntPtr.Zero;
			bool flag3 = auraEntityHelperGetTargetListMethod != null && auraEntityHelperGetLevelObjectOwnerMethod != null;
			auraFarmMethodsReady = flag && (flag2 || flag3);
			if (!auraFarmMethodsReady)
			{
				string text = ((auraResourceProtocolManagerType != null) ? auraResourceProtocolManagerType.FullName : "null");
				string text2 = ((auraInteractSystemType != null) ? auraInteractSystemType.FullName : "null");
				auraLastError = "Aura resolver incomplete. ResourceType=" + text + " InteractType=" + text2 + " Pick=" + (auraSendPickBushMethod != null) + " Attack=" + (auraSendAttackTreeMethod != null) + " Stone=" + (auraSendHitStoneMethod != null) + " InteractInstance=" + (auraInteractSystemGetInstanceMethod != null) + " InteractInstanceField=" + (auraInteractSystemInstanceField != null) + " CandidateMembers=" + (auraInteractTargetCandidateFields.Length + auraInteractTargetCandidateProperties.Length) + " InteractTargetList=" + (auraInteractSystemGetTargetListMethod != null) + " EntityHelperTargets=" + (auraEntityHelperGetTargetListMethod != null) + " EntityHelperOwner=" + (auraEntityHelperGetLevelObjectOwnerMethod != null) + " MonoPick=" + (auraMonoSendPickBushMethodPtr != IntPtr.Zero) + " MonoAttack=" + (auraMonoSendAttackTreeMethodPtr != IntPtr.Zero) + " MonoStone=" + (auraMonoSendHitStoneMethodPtr != IntPtr.Zero) + " MonoInteractInstance=" + (auraMonoInteractGetInstanceMethodPtr != IntPtr.Zero);
			}
			else
			{
				string text3 = ((!(auraResourceProtocolManagerType != null)) ? ("mono(pick=" + (auraMonoSendPickBushMethodPtr != IntPtr.Zero) + ",attack=" + (auraMonoSendAttackTreeMethodPtr != IntPtr.Zero) + ",stone=" + (auraMonoSendHitStoneMethodPtr != IntPtr.Zero) + ")") : auraResourceProtocolManagerType.Assembly.GetName().Name);
				string text4 = ((!(auraInteractSystemType != null)) ? ("mono(instance=" + (auraMonoInteractGetInstanceMethodPtr != IntPtr.Zero) + ",canCollect=" + (auraMonoInteractCanCollectionInteractionMethodPtr != IntPtr.Zero) + ",currentHandhold=" + (auraMonoInteractCurrentHandholdInteractMethodPtr != IntPtr.Zero) + ",currentTargetField=" + (auraMonoInteractCurrentTargetFieldPtr != IntPtr.Zero) + ",focusField=" + (auraMonoInteractFocusLevelObjectsFieldPtr != IntPtr.Zero) + ",selectedField=" + (auraMonoInteractSelectedFieldPtr != IntPtr.Zero) + ",selectPriorityLength=" + (auraMonoInteractSelectPriorityLengthFieldPtr != IntPtr.Zero) + ",selectPriorityArray=" + (auraMonoInteractSelectPriorityInfoArrayFieldPtr != IntPtr.Zero) + ",lookDecisions=" + (auraMonoLocalPlayerLookDecisionsFieldPtr != IntPtr.Zero) + ",lookTargetList=" + (auraMonoLocalPlayerLookTargetListFieldPtr != IntPtr.Zero) + ",ownerResolver=" + (auraMonoEntityHelperGetLevelObjectOwnerMethodPtr != IntPtr.Zero) + ")") : auraInteractSystemType.Assembly.GetName().Name);
				MelonLogger.Msg("[AuraFarm] Runtime resolver ready. Resource=" + text3 + " Interact=" + text4);
			}
		}
		catch (Exception ex)
		{
			auraLastError = "ResolveAuraFarmRuntimeMethods failed: " + ex.Message;
			auraFarmMethodsReady = false;
			MelonLogger.Msg("[AuraFarm] " + auraLastError);
		}
		return auraFarmMethodsReady;
	}

	private bool InvokeAuraPickBush(uint ownerNetId)
	{
		try
		{
			if (auraMonoSendPickBushMethodPtr != IntPtr.Zero && auraMonoRuntimeInvoke != null)
			{
				return InvokeAuraMonoPickBush(ownerNetId);
			}
			if (auraSendPickBushMethod != null)
			{
				auraSendPickBushMethod.Invoke(null, new object[1] { ownerNetId });
				return true;
			}
		}
		catch (Exception ex)
		{
			auraLastError = "SendPickBushCommand failed: " + ex.Message;
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] " + auraLastError);
			}
		}
		return false;
	}

	private bool InvokeAuraAttackTree(uint ownerNetId, bool isCombo)
	{
		try
		{
			if (auraMonoSendAttackTreeMethodPtr != IntPtr.Zero && auraMonoRuntimeInvoke != null)
			{
				return InvokeAuraMonoAttackTree(ownerNetId, isCombo);
			}
			if (auraSendAttackTreeMethod != null)
			{
				auraSendAttackTreeMethod.Invoke(null, new object[2] { ownerNetId, isCombo });
				return true;
			}
		}
		catch (Exception ex)
		{
			auraLastError = "SendAttackTreeCommand failed: " + ex.Message;
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] " + auraLastError);
			}
		}
		return false;
	}

	private bool InvokeAuraHitStone(uint ownerNetId, bool isCombo)
	{
		try
		{
			if (auraMonoSendHitStoneMethodPtr != IntPtr.Zero && auraMonoRuntimeInvoke != null)
			{
				return InvokeAuraMonoHitStone(ownerNetId, isCombo);
			}
			if (auraSendHitStoneMethod != null)
			{
				auraSendHitStoneMethod.Invoke(null, new object[2] { ownerNetId, isCombo });
				return true;
			}
		}
		catch (Exception ex)
		{
			auraLastError = "SendHitStoneCommand failed: " + ex.Message;
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] " + auraLastError);
			}
		}
		return false;
	}

	private bool CollectAuraOwnerTargets(HashSet<uint> output)
	{
		output.Clear();
		auraTargetInfoByOwnerId.Clear();
		object auraInteractSystemInstance = GetAuraInteractSystemInstance();
		if (auraInteractSystemInstance != null)
		{
			TryAddAuraFieldTarget(auraInteractSystemInstance, auraInteractSystemCurrentTargetField, output);
			TryAddAuraContainerTargets(auraInteractSystemInstance, auraInteractSystemFocusLevelObjectsField, output);
			TryAddAuraContainerTargets(auraInteractSystemInstance, auraInteractSystemSelectedField, output);
			TryAddAuraPropertyTarget(auraInteractSystemInstance, auraInteractSystemCurrentTargetProperty, output);
			TryAddAuraContainerTargets(auraInteractSystemInstance, auraInteractSystemFocusLevelObjectsProperty, output);
			TryAddAuraContainerTargets(auraInteractSystemInstance, auraInteractSystemSelectedProperty, output);
			if (output.Count == 0)
			{
				TryAddAuraTargetsFromCandidateMembers(auraInteractSystemInstance, output);
			}
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaMonoCurrentTarget(output);
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaMonoAdvancedFallbacks(output);
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaTargetLists(auraInteractSystemInstance, output);
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaAxeChecker(auraInteractSystemInstance, output);
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaSphereQuery(output);
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaCylinderScan(auraInteractSystemInstance, output);
		}
		if (output.Count == 0 && auraInteractSystemInstance == null)
		{
			auraLastError = "No aura targets found (InteractSystem/EntityHelper/Mono current target).";
		}
		return output.Count > 0;
	}

	private object GetAuraInteractSystemInstance()
	{
		if (auraInteractSystemGetInstanceMethod != null)
		{
			try
			{
				return auraInteractSystemGetInstanceMethod.Invoke(null, null);
			}
			catch (Exception ex)
			{
				auraLastError = "InteractSystem.Instance lookup failed: " + ex.Message;
			}
		}
		if (auraInteractSystemInstanceField != null)
		{
			try
			{
				return auraInteractSystemInstanceField.GetValue(null);
			}
			catch (Exception ex2)
			{
				auraLastError = "InteractSystem.Instance field lookup failed: " + ex2.Message;
			}
		}
		return null;
	}

	private unsafe bool InvokeAuraMonoPickBush(uint ownerNetId)
	{
		if (auraMonoSendPickBushMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		if (!AttachAuraMonoThread())
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		uint num = ownerNetId;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (IntPtr)(&num);
		auraMonoRuntimeInvoke(auraMonoSendPickBushMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			auraLastError = "mono SendPickBushCommand exception";
			return false;
		}
		return true;
	}

	private unsafe bool InvokeAuraMonoAttackTree(uint ownerNetId, bool isCombo)
	{
		if (auraMonoSendAttackTreeMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		if (!AttachAuraMonoThread())
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		uint num = ownerNetId;
		byte b = (isCombo ? ((byte)1) : ((byte)0));
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (IntPtr)(&num);
		ptr[1] = (IntPtr)(&b);
		auraMonoRuntimeInvoke(auraMonoSendAttackTreeMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			auraLastError = "mono SendAttackTreeCommand exception";
			return false;
		}
		return true;
	}

	private unsafe bool InvokeAuraMonoHitStone(uint ownerNetId, bool isCombo)
	{
		if (auraMonoSendHitStoneMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		if (!AttachAuraMonoThread())
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		uint num = ownerNetId;
		byte b = (isCombo ? ((byte)1) : ((byte)0));
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (IntPtr)(&num);
		ptr[1] = (IntPtr)(&b);
		auraMonoRuntimeInvoke(auraMonoSendHitStoneMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			auraLastError = "mono SendHitStoneCommand exception";
			return false;
		}
		return true;
	}

	private AuraTargetKind GetAuraTargetKind(uint ownerNetId)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		object obj = TryGetAuraOwnerEntity(ownerNetId);
		if (obj == null)
		{
			return AuraTargetKind.Unknown;
		}
		object obj2 = TryGetAuraEntityComponent(obj, auraCollectableObjectComponentType);
		if (obj2 != null)
		{
			object obj3 = null;
			if (auraCollectableObjectResTypeField != null)
			{
				obj3 = auraCollectableObjectResTypeField.GetValue(obj2);
			}
			else if (auraCollectableObjectResTypeProperty != null)
			{
				obj3 = auraCollectableObjectResTypeProperty.GetValue(obj2, null);
			}
			string text = ((obj3 != null) ? (obj3.ToString() ?? string.Empty) : string.Empty);
			if (text.IndexOf("Tree", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return AuraTargetKind.Tree;
			}
			if (text.IndexOf("Bush", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return AuraTargetKind.Bush;
			}
			if (text.IndexOf("Stone", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Meteroite", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Meteor", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return AuraTargetKind.Stone;
			}
		}
		if (TryGetAuraEntityComponent(obj, auraCollectableBushComponentType) != null || TryGetAuraEntityComponent(obj, auraDynamicBushComponentType) != null)
		{
			return AuraTargetKind.Bush;
		}
		if (TryGetAuraEntityPosition(obj, out var position))
		{
			AuraTargetKind auraTargetKindFromPosition = GetAuraTargetKindFromPosition(position);
			if (auraTargetKindFromPosition != AuraTargetKind.Unknown)
			{
				return auraTargetKindFromPosition;
			}
		}
		return AuraTargetKind.Unknown;
	}

	private AuraTargetKind GetAuraTargetKindFromPosition(Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		float auraClosestDistanceSqr = GetAuraClosestDistanceSqr(position, blueberryPositions, 25f);
		float auraClosestDistanceSqr2 = GetAuraClosestDistanceSqr(position, raspberryPositions, 25f);
		float auraClosestDistanceSqr3 = GetAuraClosestDistanceSqr(position, TreePositions, 25f);
		float auraClosestDistanceSqr4 = GetAuraClosestDistanceSqr(position, RareTreePositions, 25f);
		float auraClosestDistanceSqr5 = GetAuraClosestDistanceSqr(position, AppleTreePositions, 25f);
		float auraClosestDistanceSqr6 = GetAuraClosestDistanceSqr(position, OrangeTreePositions, 25f);
		float auraClosestDistanceSqr7 = GetAuraClosestDistanceSqr(position, RockPositions, 25f);
		float auraClosestDistanceSqr8 = GetAuraClosestDistanceSqr(position, OrePositions, 25f);
		float num = Math.Min(auraClosestDistanceSqr, auraClosestDistanceSqr2);
		float num2 = Math.Min(Math.Min(auraClosestDistanceSqr3, auraClosestDistanceSqr4), Math.Min(auraClosestDistanceSqr5, auraClosestDistanceSqr6));
		float val = Math.Min(auraClosestDistanceSqr7, auraClosestDistanceSqr8);
		float num3 = Math.Min(num, Math.Min(num2, val));
		if (num3 >= 25f)
		{
			return AuraTargetKind.Unknown;
		}
		if (num3 == num)
		{
			return AuraTargetKind.Bush;
		}
		if (num3 == num2)
		{
			return AuraTargetKind.Tree;
		}
		return AuraTargetKind.Stone;
	}

	private float GetAuraClosestDistanceSqr(Vector3 position, Vector3[] candidates, float defaultValue)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (candidates == null || candidates.Length == 0)
		{
			return defaultValue;
		}
		float num = defaultValue;
		for (int i = 0; i < candidates.Length; i++)
		{
			Vector3 val = candidates[i] - position;
			float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
			}
		}
		return num;
	}

	private object TryGetAuraOwnerEntity(uint ownerNetId)
	{
		if (ownerNetId == 0 || auraEntityUtilGetEntityMethod == null)
		{
			return null;
		}
		try
		{
			return auraEntityUtilGetEntityMethod.Invoke(null, new object[1] { ownerNetId });
		}
		catch
		{
			return null;
		}
	}

	private AuraTargetInfo GetAuraTargetInfo(uint ownerNetId)
	{
		if (ownerNetId == 0)
		{
			return null;
		}
		auraTargetInfoByOwnerId.TryGetValue(ownerNetId, out var value);
		return value;
	}

	private void RegisterAuraOwnerOnlyTarget(HashSet<uint> output, uint ownerNetId, string source)
	{
		if (ownerNetId != 0)
		{
			AuraTargetInfo auraTargetInfo = GetAuraTargetInfo(ownerNetId) ?? new AuraTargetInfo();
			auraTargetInfo.OwnerNetId = ownerNetId;
			if (auraTargetInfo.ResourceNetId == 0)
			{
				auraTargetInfo.ResourceNetId = ownerNetId;
			}
			if (auraTargetInfo.Kind == AuraTargetKind.Unknown)
			{
				auraTargetInfo.Kind = GetAuraTargetKind(ownerNetId);
			}
			if (!string.IsNullOrEmpty(source))
			{
				auraTargetInfo.Source = source;
			}
			auraTargetInfoByOwnerId[ownerNetId] = auraTargetInfo;
			auraLastDetectedResourceNetId = auraTargetInfo.ResourceNetId;
			auraLastDetectedOwnerNetId = auraTargetInfo.OwnerNetId;
			auraLastDetectedTargetNetId = auraTargetInfo.TargetNetId;
			output.Add(ownerNetId);
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Target " + source + " resourceNetId=" + auraTargetInfo.ResourceNetId + " targetNetId=" + auraTargetInfo.TargetNetId + " ownerNetId=" + auraTargetInfo.OwnerNetId + " levelResourceId=" + auraTargetInfo.LevelResourceId + " kind=" + auraTargetInfo.Kind);
			}
		}
	}

	private void RegisterAuraTargetFromLevelObjectId(HashSet<uint> output, ulong levelObjectId, string source)
	{
		if (levelObjectId == 0L)
		{
			return;
		}
		uint ownerId;
		if (TryResolveAuraTargetInfoFromLevelObjectId(levelObjectId, out var info))
		{
			auraTargetInfoByOwnerId[info.OwnerNetId] = info;
			auraLastDetectedResourceNetId = info.ResourceNetId;
			auraLastDetectedOwnerNetId = info.OwnerNetId;
			auraLastDetectedTargetNetId = info.TargetNetId;
			output.Add(info.OwnerNetId);
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Target " + source + " resourceNetId=" + info.ResourceNetId + " targetNetId=" + info.TargetNetId + " ownerNetId=" + info.OwnerNetId + " levelResourceId=" + info.LevelResourceId + " kind=" + info.Kind);
			}
		}
		else if (TryResolveOwnerIdFromLevelObjectId(levelObjectId, out ownerId) || TryResolveOwnerIdFromLevelObjectIdMono(levelObjectId, out ownerId))
		{
			RegisterAuraOwnerOnlyTarget(output, ownerId, source + ":ownerOnly");
			AuraTargetInfo auraTargetInfo = GetAuraTargetInfo(ownerId);
			if (auraTargetInfo != null && auraTargetInfo.TargetNetId == 0L)
			{
				auraTargetInfo.TargetNetId = levelObjectId;
			}
		}
		else if (levelObjectId <= uint.MaxValue)
		{
			RegisterAuraOwnerOnlyTarget(output, (uint)levelObjectId, source + ":rawFallback");
		}
	}

	private bool TryResolveAuraTargetInfoFromLevelObjectId(ulong levelObjectId, out AuraTargetInfo info)
	{
		info = null;
		object obj = TryGetAuraLevelObject(levelObjectId);
		if (obj == null)
		{
			return false;
		}
		ulong targetNetId = levelObjectId;
		if (TryGetAuraLevelObjectNetId(obj, out var targetNetId2) && targetNetId2 != 0L)
		{
			targetNetId = targetNetId2;
		}
		if (!TryGetAuraLevelObjectOwnerNetId(obj, out var ownerNetId) || ownerNetId == 0)
		{
			ownerNetId = (TryResolveOwnerIdFromLevelObjectId(levelObjectId, out var ownerId) ? ownerId : 0u);
		}
		if (ownerNetId == 0)
		{
			return false;
		}
		uint resourceId = 0u;
		TryGetAuraLevelObjectResourceId(obj, out resourceId);
		info = new AuraTargetInfo
		{
			OwnerNetId = ownerNetId,
			ResourceNetId = ownerNetId,
			TargetNetId = targetNetId,
			LevelResourceId = resourceId,
			Kind = GetAuraTargetKind(ownerNetId)
		};
		return true;
	}

	private object TryGetAuraLevelObject(ulong levelObjectId)
	{
		if (levelObjectId == 0L)
		{
			return null;
		}
		MethodInfo methodInfo = auraEntityUtilGetLevelObjectMethod ?? auraEntityHelperGetLevelObjectMethod;
		if (methodInfo == null)
		{
			return null;
		}
		try
		{
			return methodInfo.Invoke(null, new object[1] { levelObjectId });
		}
		catch
		{
			return null;
		}
	}

	private bool TryGetAuraLevelObjectNetId(object levelObject, out ulong targetNetId)
	{
		targetNetId = 0uL;
		if (levelObject == null)
		{
			return false;
		}
		try
		{
			object value = null;
			if (auraLevelObjectNetIdField != null)
			{
				value = auraLevelObjectNetIdField.GetValue(levelObject);
			}
			else if (auraLevelObjectNetIdProperty != null)
			{
				value = auraLevelObjectNetIdProperty.GetValue(levelObject, null);
			}
			return TryConvertAuraLevelObjectId(value, out targetNetId);
		}
		catch
		{
			return false;
		}
	}

	private bool TryGetAuraLevelObjectOwnerNetId(object levelObject, out uint ownerNetId)
	{
		ownerNetId = 0u;
		if (levelObject == null)
		{
			return false;
		}
		try
		{
			object value = null;
			if (auraLevelObjectOwnerNetIdField != null)
			{
				value = auraLevelObjectOwnerNetIdField.GetValue(levelObject);
			}
			else if (auraLevelObjectOwnerNetIdProperty != null)
			{
				value = auraLevelObjectOwnerNetIdProperty.GetValue(levelObject, null);
			}
			return TryConvertAuraOwnerId(value, out ownerNetId);
		}
		catch
		{
			return false;
		}
	}

	private bool TryGetAuraLevelObjectResourceId(object levelObject, out uint resourceId)
	{
		resourceId = 0u;
		if (levelObject == null)
		{
			return false;
		}
		try
		{
			object value = null;
			if (auraLevelObjectResourceIdField != null)
			{
				value = auraLevelObjectResourceIdField.GetValue(levelObject);
			}
			else if (auraLevelObjectResourceIdProperty != null)
			{
				value = auraLevelObjectResourceIdProperty.GetValue(levelObject, null);
			}
			return TryConvertAuraOwnerId(value, out resourceId);
		}
		catch
		{
			return false;
		}
	}

	private void TryCollectAuraOwnerTargetsViaSphereQuery(HashSet<uint> output)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (auraEntityUtilGetSelfPlayerEntityMethod == null || auraEntitiesSphereQueryEntitiesMethod == null)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQuery skipped: selfPlayerMethod=" + (auraEntityUtilGetSelfPlayerEntityMethod != null) + " sphereQueryMethod=" + (auraEntitiesSphereQueryEntitiesMethod != null));
			}
			return;
		}
		object obj = null;
		try
		{
			obj = auraEntityUtilGetSelfPlayerEntityMethod.Invoke(null, null);
		}
		catch (Exception ex)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQuery self entity lookup failed: " + ex.Message);
			}
			return;
		}
		if (obj == null)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQuery self entity lookup returned null.");
			}
			return;
		}
		if (!TryGetAuraEntityPosition(obj, out var position))
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQuery self entity position lookup failed.");
			}
			return;
		}
		try
		{
			Type type = obj.GetType();
			object obj2 = Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
			if (obj2 == null)
			{
				return;
			}
			object obj3 = auraEntitiesSphereQueryEntitiesMethod.Invoke(null, new object[3] { position, 8f, obj2 });
			int num = 0;
			if (obj3 is int)
			{
				num = (int)obj3;
			}
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQueryEntities count=" + num);
			}
			if (!(obj2 is IEnumerable enumerable))
			{
				return;
			}
			foreach (object item in enumerable)
			{
				if (item != null && TryGetAuraEntityNetId(item, out var ownerId) && ownerId != 0 && GetAuraTargetKind(ownerId) != AuraTargetKind.Unknown)
				{
					RegisterAuraOwnerOnlyTarget(output, ownerId, "SphereQuery");
				}
			}
			if (output.Count > 0 && auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQuery path produced " + output.Count + " targets.");
			}
		}
		catch (Exception ex2)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] SphereQueryEntities failed: " + ex2.Message);
			}
		}
	}

	private unsafe void TryCollectAuraOwnerTargetsViaAxeChecker(object interactSystem, HashSet<uint> output)
	{
		IntPtr auraMonoInteractSystemInstance = GetAuraMonoInteractSystemInstance();
		if (auraMonoInteractSystemInstance == IntPtr.Zero || auraMonoAxeCheckerClassPtr == IntPtr.Zero || auraMonoAxeCheckerInstanceFieldPtr == IntPtr.Zero || auraMonoAxeCheckerPhysicalSelectMethodPtr == IntPtr.Zero || auraMonoSelectPriorityInfoClassPtr == IntPtr.Zero)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] AxeChecker skipped: interactSystem=" + (auraMonoInteractSystemInstance != IntPtr.Zero) + " axeCheckerType=" + (auraMonoAxeCheckerClassPtr != IntPtr.Zero) + " physicalSelect=" + (auraMonoAxeCheckerPhysicalSelectMethodPtr != IntPtr.Zero) + " selectPriorityInfo=" + (auraMonoSelectPriorityInfoClassPtr != IntPtr.Zero));
			}
			return;
		}
		if (!AttachAuraMonoThread() || auraMonoClassVtable == null || auraMonoFieldStaticGetValue == null || auraMonoRuntimeInvoke == null)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] AxeChecker skipped: mono thread/vtable/api unavailable.");
			}
			return;
		}
		IntPtr intPtr = auraMonoClassVtable(auraMonoRootDomain, auraMonoAxeCheckerClassPtr);
		if (intPtr == IntPtr.Zero)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] AxeChecker skipped: class vtable null.");
			}
			return;
		}
		IntPtr intPtr2 = IntPtr.Zero;
		try
		{
			auraMonoFieldStaticGetValue(intPtr, auraMonoAxeCheckerInstanceFieldPtr, (IntPtr)(&intPtr2));
		}
		catch
		{
		}
		if (intPtr2 == IntPtr.Zero)
		{
			if (auraMonoObjectNew != null)
			{
				try
				{
					intPtr2 = auraMonoObjectNew(auraMonoRootDomain, auraMonoAxeCheckerClassPtr);
					if (intPtr2 != IntPtr.Zero && auraMonoRuntimeObjectInit != null)
					{
						auraMonoRuntimeObjectInit(intPtr2);
					}
				}
				catch
				{
					intPtr2 = IntPtr.Zero;
				}
			}
			if (intPtr2 == IntPtr.Zero)
			{
				if (auraFarmDebugLogs)
				{
					MelonLogger.Msg("[AuraFarm] AxeChecker skipped: instance null.");
				}
				return;
			}
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr3 = auraMonoRuntimeInvoke(auraMonoInteractGetPlayerMethodPtr, auraMonoInteractSystemInstance, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr3 == IntPtr.Zero)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] AxeChecker skipped: player lookup failed.");
			}
			return;
		}
		IntPtr auraMonoSelectPriorityInfoListObject = GetAuraMonoSelectPriorityInfoListObject();
		if (auraMonoSelectPriorityInfoListObject == IntPtr.Zero)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] AxeChecker skipped: SelectPriorityInfo list unavailable.");
			}
			return;
		}
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = intPtr3;
		ptr[1] = IntPtr.Zero;
		ptr[2] = auraMonoSelectPriorityInfoListObject;
		exc = IntPtr.Zero;
		auraMonoRuntimeInvoke(auraMonoAxeCheckerPhysicalSelectMethodPtr, intPtr2, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] AxeChecker failed: PhysicalSelect threw.");
			}
			return;
		}
		int auraMonoSelectPriorityListCount = GetAuraMonoSelectPriorityListCount(auraMonoSelectPriorityInfoListObject);
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] AxeChecker PhysicalSelect count=" + auraMonoSelectPriorityListCount);
		}
		for (int i = 0; i < auraMonoSelectPriorityListCount; i++)
		{
			IntPtr auraMonoSelectPriorityListItem = GetAuraMonoSelectPriorityListItem(auraMonoSelectPriorityInfoListObject, i);
			if (auraMonoSelectPriorityListItem == IntPtr.Zero || auraMonoSelectPriorityInfoShapeFieldPtr == IntPtr.Zero)
			{
				continue;
			}
			IntPtr zero = IntPtr.Zero;
			auraMonoFieldGetValue(auraMonoSelectPriorityListItem, auraMonoSelectPriorityInfoShapeFieldPtr, (IntPtr)(&zero));
			if (zero == IntPtr.Zero)
			{
				continue;
			}
			if (auraMonoDynamicLevelObjectGetUniqueIdMethodPtr == IntPtr.Zero && auraMonoObjectGetClass != null && auraMonoClassGetMethodFromName != null)
			{
				IntPtr intPtr4 = auraMonoObjectGetClass(zero);
				if (intPtr4 != IntPtr.Zero)
				{
					auraMonoDynamicLevelObjectGetUniqueIdMethodPtr = auraMonoClassGetMethodFromName(intPtr4, "GetUniqueId", 0);
				}
			}
			if (auraMonoDynamicLevelObjectGetUniqueIdMethodPtr == IntPtr.Zero)
			{
				continue;
			}
			exc = IntPtr.Zero;
			IntPtr intPtr5 = auraMonoRuntimeInvoke(auraMonoDynamicLevelObjectGetUniqueIdMethodPtr, zero, IntPtr.Zero, ref exc);
			if (!(exc != IntPtr.Zero) && !(intPtr5 == IntPtr.Zero))
			{
				ulong num = TryReadMonoUnsignedIntegral(intPtr5);
				if (num != 0L)
				{
					RegisterAuraTargetFromLevelObjectId(output, num, "AxeChecker");
				}
			}
		}
		if (auraFarmDebugLogs && output.Count > 0)
		{
			MelonLogger.Msg("[AuraFarm] AxeChecker path produced " + output.Count + " targets.");
		}
	}

	private void TryCollectAuraOwnerTargetsViaCylinderScan(object interactSystem, HashSet<uint> output)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		if (auraLevelObjectManagerType == null || auraLevelObjectManagerCylinderOverlapNonAllocMethod == null || auraEntityUtilGetSelfPlayerEntityMethod == null || auraLevelObjectTagType == null || auraCylinderType == null)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Cylinder scan skipped: levelObjectManagerType=" + (auraLevelObjectManagerType != null) + " cylinderMethod=" + (auraLevelObjectManagerCylinderOverlapNonAllocMethod != null) + " selfPlayerMethod=" + (auraEntityUtilGetSelfPlayerEntityMethod != null) + " levelObjectTagType=" + (auraLevelObjectTagType != null) + " cylinderType=" + (auraCylinderType != null));
			}
			return;
		}
		object auraLevelObjectManagerInstance = GetAuraLevelObjectManagerInstance();
		if (auraLevelObjectManagerInstance == null)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Cylinder scan skipped: LevelObjectManager.Instance null.");
			}
			return;
		}
		object obj = null;
		try
		{
			obj = auraEntityUtilGetSelfPlayerEntityMethod.Invoke(null, null);
		}
		catch (Exception ex)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Cylinder scan self entity lookup failed: " + ex.Message);
			}
			return;
		}
		if (obj == null || !TryGetAuraEntityPosition(obj, out var position))
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Cylinder scan missing self entity position.");
			}
			return;
		}
		Quaternion rotation = Quaternion.identity;
		TryGetAuraEntityRotation(obj, out rotation);
		Vector3 center = Vector3.zero;
		float radius = 8f;
		float height = 3f;
		TryGetAuraInteractCylinder(interactSystem, out center, out radius, out height);
		try
		{
			object obj2 = Activator.CreateInstance(auraCylinderType);
			if (obj2 == null)
			{
				return;
			}
			float num = height * 0.5f;
			Vector3 center2 = position + rotation * center + num * Vector3.up;
			SetAuraCylinderValue(obj2, center2, radius, height);
			Type type = ((auraEntityUtilGetLevelObjectMethod != null) ? auraEntityUtilGetLevelObjectMethod.ReturnType : null);
			if (type == null && auraEntityHelperGetLevelObjectMethod != null)
			{
				type = auraEntityHelperGetLevelObjectMethod.ReturnType;
			}
			if (type == null && auraLevelObjectNetIdField != null)
			{
				type = auraLevelObjectNetIdField.DeclaringType;
			}
			if (type == null && auraLevelObjectNetIdProperty != null)
			{
				type = auraLevelObjectNetIdProperty.DeclaringType;
			}
			if (type == null)
			{
				if (auraFarmDebugLogs)
				{
					MelonLogger.Msg("[AuraFarm] Cylinder scan missing LevelObject type.");
				}
				return;
			}
			object obj3 = Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
			if (obj3 == null)
			{
				return;
			}
			object obj4 = Enum.Parse(auraLevelObjectTagType, "Interactable");
			LayerMask val = LayerMask.op_Implicit(int.MaxValue);
			object obj5 = auraLevelObjectManagerCylinderOverlapNonAllocMethod.Invoke(auraLevelObjectManagerInstance, new object[5] { obj2, obj3, val, obj4, -1 });
			int num2 = ((obj5 is int) ? ((int)obj5) : 0);
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] CylinderOverlapNonAlloc count=" + num2);
			}
			if (!(obj3 is IEnumerable enumerable))
			{
				return;
			}
			foreach (object item in enumerable)
			{
				if (item != null && TryGetAuraLevelObjectNetId(item, out var targetNetId) && targetNetId != 0L)
				{
					RegisterAuraTargetFromLevelObjectId(output, targetNetId, "CylinderScan");
				}
			}
		}
		catch (Exception ex2)
		{
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Cylinder scan failed: " + ex2.Message);
			}
		}
	}

	private object GetAuraLevelObjectManagerInstance()
	{
		if (auraLevelObjectManagerInstanceProperty == null)
		{
			return null;
		}
		try
		{
			return auraLevelObjectManagerInstanceProperty.GetValue(null, null);
		}
		catch
		{
			return null;
		}
	}

	private bool TryGetAuraEntityRotation(object entity, out Quaternion rotation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		rotation = Quaternion.identity;
		if (entity == null)
		{
			return false;
		}
		try
		{
			object obj = null;
			if (auraEntityRotationField != null)
			{
				obj = auraEntityRotationField.GetValue(entity);
			}
			else if (auraEntityRotationProperty != null)
			{
				obj = auraEntityRotationProperty.GetValue(entity, null);
			}
			if (obj is Quaternion val)
			{
				rotation = val;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void TryGetAuraInteractCylinder(object interactSystem, out Vector3 center, out float radius, out float height)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		center = Vector3.zero;
		radius = 8f;
		height = 3f;
		if (interactSystem == null)
		{
			return;
		}
		try
		{
			object obj = null;
			if (auraInteractSystemInteractCylinderField != null)
			{
				obj = auraInteractSystemInteractCylinderField.GetValue(interactSystem);
			}
			else if (auraInteractSystemInteractCylinderProperty != null)
			{
				obj = auraInteractSystemInteractCylinderProperty.GetValue(interactSystem, null);
			}
			if (obj != null)
			{
				Type type = obj.GetType();
				object obj2 = GetFieldQuiet(type, "center")?.GetValue(obj) ?? GetPropertyQuiet(type, "center")?.GetValue(obj, null) ?? GetFieldQuiet(type, "Center")?.GetValue(obj) ?? GetPropertyQuiet(type, "Center")?.GetValue(obj, null);
				object obj3 = GetFieldQuiet(type, "radius")?.GetValue(obj) ?? GetPropertyQuiet(type, "radius")?.GetValue(obj, null) ?? GetFieldQuiet(type, "Radius")?.GetValue(obj) ?? GetPropertyQuiet(type, "Radius")?.GetValue(obj, null);
				object obj4 = GetFieldQuiet(type, "height")?.GetValue(obj) ?? GetPropertyQuiet(type, "height")?.GetValue(obj, null) ?? GetFieldQuiet(type, "Height")?.GetValue(obj) ?? GetPropertyQuiet(type, "Height")?.GetValue(obj, null);
				if (obj2 is Vector3 val)
				{
					center = val;
				}
				if (obj3 != null)
				{
					radius = Convert.ToSingle(obj3);
				}
				if (obj4 != null)
				{
					height = Convert.ToSingle(obj4);
				}
			}
		}
		catch
		{
		}
	}

	private void SetAuraCylinderValue(object cylinder, Vector3 center, float radius, float height)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (cylinder != null)
		{
			if (auraCylinderCenterField != null)
			{
				auraCylinderCenterField.SetValue(cylinder, center);
			}
			else if (auraCylinderCenterProperty != null)
			{
				auraCylinderCenterProperty.SetValue(cylinder, center, null);
			}
			if (auraCylinderRadiusField != null)
			{
				auraCylinderRadiusField.SetValue(cylinder, radius);
			}
			else if (auraCylinderRadiusProperty != null)
			{
				auraCylinderRadiusProperty.SetValue(cylinder, radius, null);
			}
			if (auraCylinderHeightField != null)
			{
				auraCylinderHeightField.SetValue(cylinder, height);
			}
			else if (auraCylinderHeightProperty != null)
			{
				auraCylinderHeightProperty.SetValue(cylinder, height, null);
			}
		}
	}

	private bool TryGetAuraEntityNetId(object entity, out uint ownerId)
	{
		ownerId = 0u;
		if (entity == null)
		{
			return false;
		}
		try
		{
			object value = null;
			if (auraEntityNetIdField != null)
			{
				value = auraEntityNetIdField.GetValue(entity);
			}
			else if (auraEntityNetIdProperty != null)
			{
				value = auraEntityNetIdProperty.GetValue(entity, null);
			}
			return TryConvertAuraOwnerId(value, out ownerId);
		}
		catch
		{
			return false;
		}
	}

	private bool TryGetAuraEntityPosition(object entity, out Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		position = Vector3.zero;
		if (entity == null)
		{
			return false;
		}
		try
		{
			object obj = null;
			if (auraEntityPositionField != null)
			{
				obj = auraEntityPositionField.GetValue(entity);
			}
			else if (auraEntityPositionProperty != null)
			{
				obj = auraEntityPositionProperty.GetValue(entity, null);
			}
			if (obj is Vector3)
			{
				position = (Vector3)obj;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private object TryGetAuraEntityComponent(object entity, Type componentType)
	{
		if (entity == null || componentType == null)
		{
			return null;
		}
		try
		{
			MethodInfo[] methods = entity.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!(methodInfo == null) && !(methodInfo.Name != "GetComponent") && methodInfo.IsGenericMethodDefinition)
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 1 && !(parameters[0].ParameterType != typeof(bool)))
					{
						return methodInfo.MakeGenericMethod(componentType).Invoke(entity, new object[1] { true });
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private unsafe void TryCollectAuraOwnerTargetsViaMonoCurrentTarget(HashSet<uint> output)
	{
		if (auraMonoRuntimeInvoke == null || auraMonoFieldGetValue == null || !AttachAuraMonoThread() || auraMonoInteractGetInstanceMethodPtr == IntPtr.Zero || auraMonoInteractCurrentTargetFieldPtr == IntPtr.Zero)
		{
			return;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoInteractGetInstanceMethodPtr, IntPtr.Zero, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero)
		{
			return;
		}
		ulong num = 0uL;
		auraMonoFieldGetValue(intPtr, auraMonoInteractCurrentTargetFieldPtr, (IntPtr)(&num));
		uint num2 = (uint)((num <= uint.MaxValue) ? num : 0u);
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] Mono _currentSelectTarget(raw)=" + num);
		}
		if (num2 != 0)
		{
			RegisterAuraOwnerOnlyTarget(output, num2, "MonoCurrentTarget");
			if (auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Mono current target path -> owner " + num2);
			}
			return;
		}
		if (num != 0L)
		{
			RegisterAuraTargetFromLevelObjectId(output, num, "MonoCurrentTargetLevelObject");
			if (output.Count > 0)
			{
				return;
			}
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaMonoFocusLevelObjects(intPtr, output);
			if (output.Count > 0 && auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Mono _focusLevelObjects path produced " + output.Count + " targets.");
			}
		}
		if (output.Count == 0)
		{
			TryCollectAuraOwnerTargetsViaMonoSelectedMap(intPtr, output);
			if (output.Count > 0 && auraFarmDebugLogs)
			{
				MelonLogger.Msg("[AuraFarm] Mono _selected path produced " + output.Count + " targets.");
			}
		}
		if (output.Count == 0)
		{
			auraLastError = "Mono target paths empty: currentTarget=0 focus/selected empty.";
			LogAuraMonoEmptyState(intPtr);
		}
	}

	private void LogAuraMonoEmptyState(IntPtr interactObj)
	{
		if (!auraFarmDebugLogs || interactObj == IntPtr.Zero)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime - auraLastEmptyStateLogAt < 1f)
		{
			return;
		}
		auraLastEmptyStateLogAt = unscaledTime;
		bool? flag = null;
		int? num = null;
		if (auraMonoRuntimeInvoke != null)
		{
			if (auraMonoInteractCanCollectionInteractionMethodPtr != IntPtr.Zero)
			{
				IntPtr exc = IntPtr.Zero;
				IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoInteractCanCollectionInteractionMethodPtr, interactObj, IntPtr.Zero, ref exc);
				if (exc == IntPtr.Zero && intPtr != IntPtr.Zero && TryUnboxMonoBoolean(intPtr, out var value))
				{
					flag = value;
				}
			}
			if (auraMonoInteractCurrentHandholdInteractMethodPtr != IntPtr.Zero)
			{
				IntPtr exc2 = IntPtr.Zero;
				IntPtr intPtr2 = auraMonoRuntimeInvoke(auraMonoInteractCurrentHandholdInteractMethodPtr, interactObj, IntPtr.Zero, ref exc2);
				if (exc2 == IntPtr.Zero && intPtr2 != IntPtr.Zero && TryUnboxMonoInt32(intPtr2, out var value2))
				{
					num = value2;
				}
			}
		}
		MelonLogger.Msg("[AuraFarm] Mono empty state: canCollect=" + (flag.HasValue ? flag.Value.ToString() : "n/a") + " currentHandholdInteract=" + (num.HasValue ? num.Value.ToString() : "n/a"));
	}

	private unsafe bool TryUnboxMonoInt32(IntPtr boxed, out int value)
	{
		value = 0;
		if (boxed == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectUnbox(boxed);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		value = *(int*)(void*)intPtr;
		return true;
	}

	private unsafe bool TryResolveOwnerIdFromLevelObjectIdMono(ulong levelObjectId, out uint ownerId)
	{
		ownerId = 0u;
		if (auraMonoRuntimeInvoke == null || auraMonoEntityHelperGetLevelObjectOwnerMethodPtr == IntPtr.Zero)
		{
			return false;
		}
		if (!AttachAuraMonoThread())
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		ulong num = levelObjectId;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (IntPtr)(&num);
		IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoEntityHelperGetLevelObjectOwnerMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero)
		{
			return false;
		}
		return TryUnboxMonoUInt32(intPtr, out ownerId);
	}

	private unsafe bool TryUnboxMonoUInt32(IntPtr boxed, out uint value)
	{
		value = 0u;
		if (boxed == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectUnbox(boxed);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		value = *(uint*)(void*)intPtr;
		return value != 0;
	}

	private unsafe ulong TryReadMonoUnsignedIntegral(IntPtr boxed)
	{
		if (boxed == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return 0uL;
		}
		IntPtr intPtr = auraMonoObjectUnbox(boxed);
		if (intPtr == IntPtr.Zero)
		{
			return 0uL;
		}
		if (TryUnboxMonoUInt32(boxed, out var value))
		{
			return value;
		}
		return *(ulong*)(void*)intPtr;
	}

	private unsafe bool TryUnboxMonoBoolean(IntPtr boxed, out bool value)
	{
		value = false;
		if (boxed == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectUnbox(boxed);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		value = *(byte*)(void*)intPtr != 0;
		return true;
	}

	private unsafe bool TryConvertMonoBoxedTargetToOwnerId(IntPtr boxed, out uint ownerId)
	{
		ownerId = 0u;
		if (boxed == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return false;
		}
		if (auraMonoObjectGetClass != null && auraMonoClassIsValueType != null)
		{
			IntPtr intPtr = auraMonoObjectGetClass(boxed);
			if (intPtr == IntPtr.Zero || auraMonoClassIsValueType(intPtr) == 0)
			{
				return false;
			}
		}
		IntPtr intPtr2 = auraMonoObjectUnbox(boxed);
		if (intPtr2 == IntPtr.Zero)
		{
			return false;
		}
		uint num = *(uint*)(void*)intPtr2;
		if (num != 0)
		{
			ownerId = num;
			return true;
		}
		ulong num2 = *(ulong*)(void*)intPtr2;
		if (num2 == 0L)
		{
			return false;
		}
		if (num2 <= uint.MaxValue)
		{
			ownerId = (uint)num2;
			return true;
		}
		return TryResolveOwnerIdFromLevelObjectIdMono(num2, out ownerId);
	}

	private unsafe void TryCollectAuraOwnerTargetsViaMonoFocusLevelObjects(IntPtr interactObj, HashSet<uint> output)
	{
		if (interactObj == IntPtr.Zero || auraMonoInteractFocusLevelObjectsFieldPtr == IntPtr.Zero || auraMonoFieldGetValue == null)
		{
			return;
		}
		IntPtr zero = IntPtr.Zero;
		auraMonoFieldGetValue(interactObj, auraMonoInteractFocusLevelObjectsFieldPtr, (IntPtr)(&zero));
		if (zero == IntPtr.Zero || !EnsureAuraMonoFocusSetAccessors(zero))
		{
			return;
		}
		int auraMonoIntCount = GetAuraMonoIntCount(zero, auraMonoFocusSetCountMethodPtr);
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] Mono _focusLevelObjects count=" + auraMonoIntCount);
		}
		if (auraMonoIntCount <= 0)
		{
			return;
		}
		IntPtr intPtr = CreateAuraMonoUInt64ArrayObject(auraMonoIntCount);
		if (!(intPtr == IntPtr.Zero))
		{
			IntPtr exc = IntPtr.Zero;
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = intPtr;
			auraMonoRuntimeInvoke(auraMonoFocusSetCopyToMethodPtr, zero, (IntPtr)ptr, ref exc);
			if (!(exc != IntPtr.Zero))
			{
				AddOwnerTargetsFromMonoUInt64Array(intPtr, output, "Mono _focusLevelObjects");
			}
		}
	}

	private unsafe void TryCollectAuraOwnerTargetsViaMonoSelectedMap(IntPtr interactObj, HashSet<uint> output)
	{
		if (interactObj == IntPtr.Zero || auraMonoInteractSelectedFieldPtr == IntPtr.Zero || auraMonoFieldGetValue == null)
		{
			return;
		}
		IntPtr zero = IntPtr.Zero;
		auraMonoFieldGetValue(interactObj, auraMonoInteractSelectedFieldPtr, (IntPtr)(&zero));
		if (zero == IntPtr.Zero || !EnsureAuraMonoSelectedKeyAccessors(zero, out var keysObj) || keysObj == IntPtr.Zero)
		{
			return;
		}
		int auraMonoIntCount = GetAuraMonoIntCount(keysObj, auraMonoSelectedKeysCountMethodPtr);
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] Mono _selected.Keys count=" + auraMonoIntCount);
		}
		if (auraMonoIntCount <= 0)
		{
			return;
		}
		IntPtr intPtr = CreateAuraMonoUInt64ArrayObject(auraMonoIntCount);
		if (!(intPtr == IntPtr.Zero))
		{
			int num = 0;
			IntPtr exc = IntPtr.Zero;
			IntPtr* ptr = stackalloc IntPtr[2];
			*ptr = intPtr;
			ptr[1] = (IntPtr)(&num);
			auraMonoRuntimeInvoke(auraMonoSelectedKeysCopyToMethodPtr, keysObj, (IntPtr)ptr, ref exc);
			if (!(exc != IntPtr.Zero))
			{
				AddOwnerTargetsFromMonoUInt64Array(intPtr, output, "Mono _selected.Keys");
			}
		}
	}

	private unsafe void TryCollectAuraOwnerTargetsViaMonoCollectionField(IntPtr interactObj, IntPtr fieldPtr, HashSet<uint> output)
	{
		if (interactObj == IntPtr.Zero || fieldPtr == IntPtr.Zero || auraMonoFieldGetValue == null)
		{
			return;
		}
		IntPtr zero = IntPtr.Zero;
		auraMonoFieldGetValue(interactObj, fieldPtr, (IntPtr)(&zero));
		if (!(zero == IntPtr.Zero))
		{
			if (TryConvertMonoBoxedTargetToOwnerId(zero, out var ownerId))
			{
				output.Add(ownerId);
			}
			else
			{
				TryCollectAuraOwnerTargetsFromMonoEnumerable(zero, output);
			}
		}
	}

	private void TryCollectAuraOwnerTargetsFromMonoEnumerable(IntPtr enumerableObj, HashSet<uint> output)
	{
		if (enumerableObj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null)
		{
			return;
		}
		IntPtr intPtr = auraMonoObjectGetClass(enumerableObj);
		if (intPtr == IntPtr.Zero)
		{
			return;
		}
		IntPtr intPtr2 = auraMonoClassGetMethodFromName(intPtr, "GetEnumerator", 0);
		if (intPtr2 == IntPtr.Zero)
		{
			return;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr3 = auraMonoRuntimeInvoke(intPtr2, enumerableObj, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr3 == IntPtr.Zero)
		{
			return;
		}
		IntPtr intPtr4 = auraMonoObjectGetClass(intPtr3);
		if (intPtr4 == IntPtr.Zero)
		{
			return;
		}
		IntPtr intPtr5 = auraMonoClassGetMethodFromName(intPtr4, "MoveNext", 0);
		IntPtr intPtr6 = auraMonoClassGetMethodFromName(intPtr4, "get_Current", 0);
		if (intPtr5 == IntPtr.Zero || intPtr6 == IntPtr.Zero)
		{
			return;
		}
		for (int i = 0; i < 256; i++)
		{
			exc = IntPtr.Zero;
			IntPtr intPtr7 = auraMonoRuntimeInvoke(intPtr5, intPtr3, IntPtr.Zero, ref exc);
			if (!(exc != IntPtr.Zero) && !(intPtr7 == IntPtr.Zero) && TryUnboxMonoBoolean(intPtr7, out var value) && value)
			{
				exc = IntPtr.Zero;
				IntPtr intPtr8 = auraMonoRuntimeInvoke(intPtr6, intPtr3, IntPtr.Zero, ref exc);
				if (!(exc != IntPtr.Zero) && !(intPtr8 == IntPtr.Zero))
				{
					TryCollectAuraOwnerTargetFromMonoItem(intPtr8, output);
				}
				continue;
			}
			break;
		}
	}

	private bool EnsureAuraMonoFocusSetAccessors(IntPtr setObj)
	{
		if (setObj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectGetClass(setObj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		if (auraMonoFocusSetCountMethodPtr == IntPtr.Zero)
		{
			auraMonoFocusSetCountMethodPtr = auraMonoClassGetMethodFromName(intPtr, "get_Count", 0);
		}
		if (auraMonoFocusSetCopyToMethodPtr == IntPtr.Zero)
		{
			auraMonoFocusSetCopyToMethodPtr = auraMonoClassGetMethodFromName(intPtr, "CopyTo", 1);
		}
		if (auraMonoFocusSetCountMethodPtr != IntPtr.Zero)
		{
			return auraMonoFocusSetCopyToMethodPtr != IntPtr.Zero;
		}
		return false;
	}

	private bool EnsureAuraMonoSelectedKeyAccessors(IntPtr mapObj, out IntPtr keysObj)
	{
		keysObj = IntPtr.Zero;
		if (mapObj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		IntPtr intPtr = auraMonoObjectGetClass(mapObj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		if (auraMonoSelectedGetKeysMethodPtr == IntPtr.Zero)
		{
			auraMonoSelectedGetKeysMethodPtr = auraMonoClassGetMethodFromName(intPtr, "get_Keys", 0);
		}
		if (auraMonoSelectedGetKeysMethodPtr == IntPtr.Zero)
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		keysObj = auraMonoRuntimeInvoke(auraMonoSelectedGetKeysMethodPtr, mapObj, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || keysObj == IntPtr.Zero)
		{
			keysObj = IntPtr.Zero;
			return false;
		}
		IntPtr intPtr2 = auraMonoObjectGetClass(keysObj);
		if (intPtr2 == IntPtr.Zero)
		{
			keysObj = IntPtr.Zero;
			return false;
		}
		if (auraMonoSelectedKeysCountMethodPtr == IntPtr.Zero)
		{
			auraMonoSelectedKeysCountMethodPtr = auraMonoClassGetMethodFromName(intPtr2, "get_Count", 0);
		}
		if (auraMonoSelectedKeysCopyToMethodPtr == IntPtr.Zero)
		{
			auraMonoSelectedKeysCopyToMethodPtr = auraMonoClassGetMethodFromName(intPtr2, "CopyTo", 2);
		}
		if (auraMonoSelectedKeysCountMethodPtr != IntPtr.Zero)
		{
			return auraMonoSelectedKeysCopyToMethodPtr != IntPtr.Zero;
		}
		return false;
	}

	private int GetAuraMonoIntCount(IntPtr obj, IntPtr methodPtr)
	{
		if (obj == IntPtr.Zero || methodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return 0;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr = auraMonoRuntimeInvoke(methodPtr, obj, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero)
		{
			return 0;
		}
		TryUnboxMonoInt32(intPtr, out var value);
		return value;
	}

	private IntPtr CreateAuraMonoUInt64ArrayObject(int length)
	{
		if (length <= 0 || !AttachAuraMonoThread() || auraMonoArrayNew == null || auraMonoUInt64ClassPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		return auraMonoArrayNew(auraMonoRootDomain, auraMonoUInt64ClassPtr, new UIntPtr((uint)length));
	}

	private void AddOwnerTargetsFromMonoUInt64Array(IntPtr arrayObj, HashSet<uint> output, string label)
	{
		if (arrayObj == IntPtr.Zero || auraMonoArrayLength == null || auraMonoArrayAddrWithSize == null)
		{
			return;
		}
		ulong num = auraMonoArrayLength(arrayObj).ToUInt64();
		for (int i = 0; i < (int)num; i++)
		{
			IntPtr intPtr = auraMonoArrayAddrWithSize(arrayObj, 8, (UIntPtr)(ulong)i);
			if (intPtr == IntPtr.Zero)
			{
				continue;
			}
			ulong num2 = (ulong)Marshal.ReadInt64(intPtr);
			if (num2 == 0L)
			{
				continue;
			}
			int count = output.Count;
			RegisterAuraTargetFromLevelObjectId(output, num2, label + "[" + i + "]");
			if (output.Count <= count || !auraFarmDebugLogs || i >= 3)
			{
				continue;
			}
			AuraTargetInfo value = null;
			foreach (uint item in output)
			{
				if (auraTargetInfoByOwnerId.TryGetValue(item, out value) && value.TargetNetId == num2)
				{
					MelonLogger.Msg("[AuraFarm] " + label + "[" + i + "] levelObjectId=" + num2 + " ownerId=" + value.OwnerNetId);
					break;
				}
			}
		}
	}

	private bool EnsureAuraMonoArrayGetValueAccessor(IntPtr arrayObj)
	{
		if (arrayObj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null)
		{
			return false;
		}
		if (auraMonoArrayGetValueMethodPtr != IntPtr.Zero)
		{
			return true;
		}
		IntPtr intPtr = auraMonoObjectGetClass(arrayObj);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		auraMonoArrayGetValueMethodPtr = auraMonoClassGetMethodFromName(intPtr, "GetValue", 1);
		return auraMonoArrayGetValueMethodPtr != IntPtr.Zero;
	}

	private unsafe IntPtr GetAuraMonoArrayValue(IntPtr arrayObj, int index)
	{
		if (arrayObj == IntPtr.Zero || auraMonoRuntimeInvoke == null || !EnsureAuraMonoArrayGetValueAccessor(arrayObj))
		{
			return IntPtr.Zero;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (IntPtr)(&index);
		return auraMonoRuntimeInvoke(auraMonoArrayGetValueMethodPtr, arrayObj, (IntPtr)ptr, ref exc);
	}

	private void TryCollectAuraOwnerTargetFromMonoItem(IntPtr itemObj, HashSet<uint> output)
	{
		if (TryConvertMonoBoxedTargetToOwnerId(itemObj, out var ownerId))
		{
			output.Add(ownerId);
		}
		else
		{
			if (auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null || auraMonoRuntimeInvoke == null)
			{
				return;
			}
			IntPtr intPtr = auraMonoObjectGetClass(itemObj);
			if (intPtr == IntPtr.Zero)
			{
				return;
			}
			IntPtr intPtr2 = auraMonoClassGetMethodFromName(intPtr, "get_Key", 0);
			if (!(intPtr2 == IntPtr.Zero))
			{
				IntPtr exc = IntPtr.Zero;
				IntPtr intPtr3 = auraMonoRuntimeInvoke(intPtr2, itemObj, IntPtr.Zero, ref exc);
				if (!(exc != IntPtr.Zero) && !(intPtr3 == IntPtr.Zero) && TryConvertMonoBoxedTargetToOwnerId(intPtr3, out ownerId))
				{
					output.Add(ownerId);
				}
			}
		}
	}

	private void ResolveAuraFarmRuntimeMethodsViaMono()
	{
		if (!EnsureAuraMonoApiReady() || !AttachAuraMonoThread())
		{
			return;
		}
		try
		{
			IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTDataAndProtocol", "XDTDataAndProtocol.dll" });
			if (intPtr != IntPtr.Zero && auraMonoClassFromName != null && auraMonoClassGetMethodFromName != null)
			{
				IntPtr intPtr2 = auraMonoClassFromName(intPtr, "XDTDataAndProtocol.ProtocolService.Resource", "ResourceProtocolManager");
				if (intPtr2 != IntPtr.Zero)
				{
					if (auraMonoSendPickBushMethodPtr == IntPtr.Zero)
					{
						auraMonoSendPickBushMethodPtr = auraMonoClassGetMethodFromName(intPtr2, "SendPickBushCommand", 1);
					}
					if (auraMonoSendAttackTreeMethodPtr == IntPtr.Zero)
					{
						auraMonoSendAttackTreeMethodPtr = auraMonoClassGetMethodFromName(intPtr2, "SendAttackTreeCommand", 2);
					}
					if (auraMonoSendHitStoneMethodPtr == IntPtr.Zero)
					{
						auraMonoSendHitStoneMethodPtr = auraMonoClassGetMethodFromName(intPtr2, "SendHitStoneCommand", 2);
					}
				}
			}
			IntPtr intPtr3 = FindAuraMonoImage(new string[2] { "XDTLevelAndEntity", "XDTLevelAndEntity.dll" });
			IntPtr intPtr4 = FindAuraMonoImage(new string[4] { "mscorlib", "mscorlib.dll", "System.Private.CoreLib", "System.Private.CoreLib.dll" });
			if (auraMonoClassFromName != null && auraMonoClassGetMethodFromName != null)
			{
				IntPtr intPtr5 = IntPtr.Zero;
				if (intPtr3 != IntPtr.Zero)
				{
					intPtr5 = auraMonoClassFromName(intPtr3, "XDTLevelAndEntity.BaseSystem.InteractSystem", "InteractSystem");
				}
				if (intPtr5 == IntPtr.Zero)
				{
					intPtr5 = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.BaseSystem.InteractSystem", "InteractSystem");
				}
				if (intPtr5 != IntPtr.Zero)
				{
					auraMonoInteractSystemClassPtr = intPtr5;
					if (auraMonoInteractGetInstanceMethodPtr == IntPtr.Zero)
					{
						auraMonoInteractGetInstanceMethodPtr = auraMonoClassGetMethodFromName(intPtr5, "get_Instance", 0);
					}
					if (auraMonoInteractGetPlayerMethodPtr == IntPtr.Zero)
					{
						auraMonoInteractGetPlayerMethodPtr = auraMonoClassGetMethodFromName(intPtr5, "get_player", 0);
					}
					if (auraMonoInteractCanCollectionInteractionMethodPtr == IntPtr.Zero)
					{
						auraMonoInteractCanCollectionInteractionMethodPtr = auraMonoClassGetMethodFromName(intPtr5, "CanCollectionInteraction", 0);
					}
					if (auraMonoInteractCurrentHandholdInteractMethodPtr == IntPtr.Zero)
					{
						auraMonoInteractCurrentHandholdInteractMethodPtr = auraMonoClassGetMethodFromName(intPtr5, "CurrentHandholdInteract", 0);
					}
					if (auraMonoInteractCurrentTargetFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
					{
						auraMonoInteractCurrentTargetFieldPtr = auraMonoClassGetFieldFromName(intPtr5, "_currentSelectTarget");
					}
					if (auraMonoInteractFocusLevelObjectsFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
					{
						auraMonoInteractFocusLevelObjectsFieldPtr = auraMonoClassGetFieldFromName(intPtr5, "_focusLevelObjects");
					}
					if (auraMonoInteractSelectedFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
					{
						auraMonoInteractSelectedFieldPtr = auraMonoClassGetFieldFromName(intPtr5, "_selected");
					}
					if (auraMonoInteractSelectPriorityLengthFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
					{
						auraMonoInteractSelectPriorityLengthFieldPtr = auraMonoClassGetFieldFromName(intPtr5, "_selectPriorityLength");
					}
					if (auraMonoInteractSelectPriorityInfoArrayFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
					{
						auraMonoInteractSelectPriorityInfoArrayFieldPtr = auraMonoClassGetFieldFromName(intPtr5, "_selectPriorityInfoArray");
					}
				}
				IntPtr intPtr6 = IntPtr.Zero;
				if (intPtr3 != IntPtr.Zero)
				{
					intPtr6 = auraMonoClassFromName(intPtr3, "XDTLevelAndEntity.Utils", "EntityHelper");
				}
				if (intPtr6 == IntPtr.Zero)
				{
					intPtr6 = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.Utils", "EntityHelper");
				}
				if (intPtr6 != IntPtr.Zero && auraMonoEntityHelperGetLevelObjectOwnerMethodPtr == IntPtr.Zero)
				{
					auraMonoEntityHelperGetLevelObjectOwnerMethodPtr = auraMonoClassGetMethodFromName(intPtr6, "GetLevelObjectOwner", 1);
				}
				if (auraMonoAxeCheckerClassPtr == IntPtr.Zero)
				{
					if (intPtr3 != IntPtr.Zero)
					{
						auraMonoAxeCheckerClassPtr = auraMonoClassFromName(intPtr3, "XDTLevelAndEntity.Gameplay.Component.Equip", "HandholdCylinderChecker");
					}
					if (auraMonoAxeCheckerClassPtr == IntPtr.Zero)
					{
						auraMonoAxeCheckerClassPtr = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.Gameplay.Component.Equip", "HandholdCylinderChecker");
					}
					if (auraMonoAxeCheckerClassPtr == IntPtr.Zero)
					{
						if (intPtr3 != IntPtr.Zero)
						{
							auraMonoAxeCheckerClassPtr = auraMonoClassFromName(intPtr3, "XDTLevelAndEntity.Gameplay.Component.Equip", "AxeChecker");
						}
						if (auraMonoAxeCheckerClassPtr == IntPtr.Zero)
						{
							auraMonoAxeCheckerClassPtr = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.Gameplay.Component.Equip", "AxeChecker");
						}
					}
				}
				if (auraMonoAxeCheckerClassPtr != IntPtr.Zero)
				{
					if (auraMonoAxeCheckerInstanceFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
					{
						auraMonoAxeCheckerInstanceFieldPtr = auraMonoClassGetFieldFromName(auraMonoAxeCheckerClassPtr, "Instance");
					}
					if (auraMonoAxeCheckerPhysicalSelectMethodPtr == IntPtr.Zero)
					{
						auraMonoAxeCheckerPhysicalSelectMethodPtr = auraMonoClassGetMethodFromName(auraMonoAxeCheckerClassPtr, "PhysicalSelect", 3);
					}
				}
				IntPtr intPtr7 = IntPtr.Zero;
				if (intPtr3 != IntPtr.Zero)
				{
					intPtr7 = auraMonoClassFromName(intPtr3, "XDTLevelAndEntity.Gameplay.Component.Player", "LocalPlayerComponent");
				}
				if (intPtr7 == IntPtr.Zero)
				{
					intPtr7 = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.Gameplay.Component.Player", "LocalPlayerComponent");
				}
				if (intPtr7 != IntPtr.Zero && auraMonoLocalPlayerLookDecisionsFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
				{
					auraMonoLocalPlayerLookDecisionsFieldPtr = auraMonoClassGetFieldFromName(intPtr7, "_lookAtDecisions");
				}
				if (auraMonoLocalPlayerLookInteractTargetClassPtr == IntPtr.Zero)
				{
					if (intPtr3 != IntPtr.Zero)
					{
						auraMonoLocalPlayerLookInteractTargetClassPtr = auraMonoClassFromName(intPtr3, "XDTLevelAndEntity.Gameplay.Component.Player", "LocalPlayerLookInteractTarget");
					}
					if (auraMonoLocalPlayerLookInteractTargetClassPtr == IntPtr.Zero)
					{
						auraMonoLocalPlayerLookInteractTargetClassPtr = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.Gameplay.Component.Player", "LocalPlayerLookInteractTarget");
					}
				}
				if (auraMonoLocalPlayerLookInteractTargetClassPtr != IntPtr.Zero && auraMonoLocalPlayerLookTargetListFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
				{
					auraMonoLocalPlayerLookTargetListFieldPtr = auraMonoClassGetFieldFromName(auraMonoLocalPlayerLookInteractTargetClassPtr, "_targetList");
				}
			}
			if (auraMonoClassFromName != null)
			{
				if (auraMonoSelectPriorityInfoClassPtr == IntPtr.Zero && intPtr != IntPtr.Zero)
				{
					auraMonoSelectPriorityInfoClassPtr = auraMonoClassFromName(intPtr, "XDTLevelAndEntity.BaseSystem.InteractSystem", "SelectPriorityInfo");
				}
				if (auraMonoSelectPriorityInfoClassPtr == IntPtr.Zero)
				{
					auraMonoSelectPriorityInfoClassPtr = FindAuraMonoClassAcrossLoadedAssemblies("XDTLevelAndEntity.BaseSystem.InteractSystem", "SelectPriorityInfo");
				}
				if (auraMonoSelectPriorityInfoClassPtr != IntPtr.Zero && auraMonoSelectPriorityInfoShapeFieldPtr == IntPtr.Zero && auraMonoClassGetFieldFromName != null)
				{
					auraMonoSelectPriorityInfoShapeFieldPtr = auraMonoClassGetFieldFromName(auraMonoSelectPriorityInfoClassPtr, "shape");
				}
			}
			if (!(intPtr4 != IntPtr.Zero) || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null)
			{
				return;
			}
			if (auraMonoTypeGetTypeMethodPtr == IntPtr.Zero)
			{
				IntPtr intPtr8 = auraMonoClassFromName(intPtr4, "System", "Type");
				if (intPtr8 != IntPtr.Zero)
				{
					auraMonoTypeGetTypeMethodPtr = auraMonoClassGetMethodFromName(intPtr8, "GetType", 1);
				}
			}
			if (auraMonoActivatorCreateInstanceMethodPtr == IntPtr.Zero)
			{
				IntPtr intPtr9 = auraMonoClassFromName(intPtr4, "System", "Activator");
				if (intPtr9 != IntPtr.Zero)
				{
					auraMonoActivatorCreateInstanceMethodPtr = auraMonoClassGetMethodFromName(intPtr9, "CreateInstance", 1);
				}
			}
			if (auraMonoUInt64ClassPtr == IntPtr.Zero)
			{
				auraMonoUInt64ClassPtr = auraMonoClassFromName(intPtr4, "System", "UInt64");
			}
		}
		catch (Exception ex)
		{
			if (string.IsNullOrEmpty(auraLastError))
			{
				auraLastError = "Mono resolver failed: " + ex.Message;
			}
		}
	}

	private bool EnsureAuraMonoApiReady()
	{
		if (auraMonoApiReady)
		{
			return true;
		}
		IntPtr auraMonoModuleHandle = GetAuraMonoModuleHandle();
		if (auraMonoModuleHandle == IntPtr.Zero)
		{
			return false;
		}
		auraMonoGetRootDomain = GetAuraMonoExport<MonoGetRootDomainDelegate>(auraMonoModuleHandle, "mono_get_root_domain");
		auraMonoThreadAttach = GetAuraMonoExport<MonoThreadAttachDelegate>(auraMonoModuleHandle, "mono_thread_attach");
		auraMonoImageLoaded = GetAuraMonoExport<MonoImageLoadedDelegate>(auraMonoModuleHandle, "mono_image_loaded");
		auraMonoClassFromName = GetAuraMonoExport<MonoClassFromNameDelegate>(auraMonoModuleHandle, "mono_class_from_name");
		auraMonoClassGetMethodFromName = GetAuraMonoExport<MonoClassGetMethodFromNameDelegate>(auraMonoModuleHandle, "mono_class_get_method_from_name");
		auraMonoClassGetFieldFromName = GetAuraMonoExport<MonoClassGetFieldFromNameDelegate>(auraMonoModuleHandle, "mono_class_get_field_from_name");
		auraMonoFieldGetValue = GetAuraMonoExport<MonoFieldGetValueDelegate>(auraMonoModuleHandle, "mono_field_get_value");
		auraMonoFieldGetValueObject = GetAuraMonoExport<MonoFieldGetValueObjectDelegate>(auraMonoModuleHandle, "mono_field_get_value_object");
		auraMonoRuntimeInvoke = GetAuraMonoExport<MonoRuntimeInvokeDelegate>(auraMonoModuleHandle, "mono_runtime_invoke");
		auraMonoObjectUnbox = GetAuraMonoExport<MonoObjectUnboxDelegate>(auraMonoModuleHandle, "mono_object_unbox");
		auraMonoStringNew = GetAuraMonoExport<MonoStringNewDelegate>(auraMonoModuleHandle, "mono_string_new");
		auraMonoStringToUtf8 = GetAuraMonoExport<MonoStringToUtf8Delegate>(auraMonoModuleHandle, "mono_string_to_utf8");
		auraMonoFree = GetAuraMonoExport<MonoFreeDelegate>(auraMonoModuleHandle, "mono_free");
		auraMonoObjectGetClass = GetAuraMonoExport<MonoObjectGetClassDelegate>(auraMonoModuleHandle, "mono_object_get_class");
		auraMonoClassIsValueType = GetAuraMonoExport<MonoClassIsValueTypeDelegate>(auraMonoModuleHandle, "mono_class_is_valuetype");
		auraMonoClassGetParent = GetAuraMonoExport<MonoClassGetParentDelegate>(auraMonoModuleHandle, "mono_class_get_parent");
		auraMonoArrayLength = GetAuraMonoExport<MonoArrayLengthDelegate>(auraMonoModuleHandle, "mono_array_length");
		auraMonoArrayAddrWithSize = GetAuraMonoExport<MonoArrayAddrWithSizeDelegate>(auraMonoModuleHandle, "mono_array_addr_with_size");
		auraMonoArrayNew = GetAuraMonoExport<MonoArrayNewDelegate>(auraMonoModuleHandle, "mono_array_new");
		auraMonoClassVtable = GetAuraMonoExport<MonoClassVtableDelegate>(auraMonoModuleHandle, "mono_class_vtable");
		auraMonoFieldStaticGetValue = GetAuraMonoExport<MonoFieldStaticGetValueDelegate>(auraMonoModuleHandle, "mono_field_static_get_value");
		auraMonoObjectNew = GetAuraMonoExport<MonoObjectNewDelegate>(auraMonoModuleHandle, "mono_object_new");
		auraMonoRuntimeObjectInit = GetAuraMonoExport<MonoRuntimeObjectInitDelegate>(auraMonoModuleHandle, "mono_runtime_object_init");
		auraMonoApiReady = auraMonoGetRootDomain != null && auraMonoThreadAttach != null && auraMonoImageLoaded != null && auraMonoClassFromName != null && auraMonoClassGetMethodFromName != null && auraMonoClassGetFieldFromName != null && auraMonoFieldGetValue != null && auraMonoRuntimeInvoke != null && auraMonoObjectUnbox != null && auraMonoStringNew != null;
		if (auraMonoApiReady)
		{
			auraMonoRootDomain = auraMonoGetRootDomain();
		}
		if (auraMonoApiReady)
		{
			return auraMonoRootDomain != IntPtr.Zero;
		}
		return false;
	}

	private bool AttachAuraMonoThread()
	{
		if (!auraMonoApiReady || auraMonoThreadAttach == null || auraMonoRootDomain == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			auraMonoThreadAttach(auraMonoRootDomain);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private IntPtr FindAuraMonoImage(string[] names)
	{
		if (!auraMonoApiReady || auraMonoImageLoaded == null || names == null)
		{
			return IntPtr.Zero;
		}
		foreach (string text in names)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			try
			{
				IntPtr intPtr = auraMonoImageLoaded(text);
				if (intPtr != IntPtr.Zero)
				{
					return intPtr;
				}
			}
			catch
			{
			}
		}
		return IntPtr.Zero;
	}

	private IntPtr GetAuraMonoModuleHandle()
	{
		string[] array = new string[3] { "mono-2.0-bdwgc.dll", "mono-2.0-sgen.dll", "mono.dll" };
		for (int i = 0; i < array.Length; i++)
		{
			IntPtr moduleHandle = GetModuleHandle(array[i]);
			if (moduleHandle != IntPtr.Zero)
			{
				return moduleHandle;
			}
		}
		return IntPtr.Zero;
	}

	private IntPtr FindAuraMonoClassAcrossLoadedAssemblies(string nameSpace, string className)
	{
		if (!auraMonoApiReady || auraMonoClassFromName == null || string.IsNullOrWhiteSpace(nameSpace) || string.IsNullOrWhiteSpace(className))
		{
			return IntPtr.Zero;
		}
		try
		{
			Type type = Type.GetType("Il2CppMonoGame.MonoHost, Il2CppMonoGame", throwOnError: false);
			if (type == null)
			{
				return IntPtr.Zero;
			}
			PropertyInfo property = type.GetProperty("Current", BindingFlags.Static | BindingFlags.Public);
			object obj = ((property != null) ? property.GetValue(null, null) : null);
			if (obj == null)
			{
				return IntPtr.Zero;
			}
			FieldInfo field = type.GetField("_loadedAssemblies", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(((field != null) ? field.GetValue(obj) : null) is IEnumerable enumerable))
			{
				return IntPtr.Zero;
			}
			foreach (object item in enumerable)
			{
				if (item == null)
				{
					continue;
				}
				Type type2 = item.GetType();
				object obj2 = null;
				PropertyInfo property2 = type2.GetProperty("Value", BindingFlags.Instance | BindingFlags.Public);
				if (property2 != null)
				{
					obj2 = property2.GetValue(item, null);
				}
				if (obj2 == null)
				{
					continue;
				}
				PropertyInfo property3 = obj2.GetType().GetProperty("Image", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				object obj3 = ((property3 != null) ? property3.GetValue(obj2, null) : null);
				if (obj3 == null)
				{
					continue;
				}
				PropertyInfo property4 = obj3.GetType().GetProperty("Handle", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (!(property4 == null) && property4.GetValue(obj3, null) is IntPtr intPtr && !(intPtr == IntPtr.Zero))
				{
					IntPtr intPtr2 = auraMonoClassFromName(intPtr, nameSpace, className);
					if (intPtr2 != IntPtr.Zero)
					{
						return intPtr2;
					}
				}
			}
		}
		catch
		{
		}
		return IntPtr.Zero;
	}

	private T GetAuraMonoExport<T>(IntPtr module, string exportName) where T : class
	{
		if (module == IntPtr.Zero || string.IsNullOrEmpty(exportName))
		{
			return null;
		}
		IntPtr procAddress = GetProcAddress(module, exportName);
		if (procAddress == IntPtr.Zero)
		{
			return null;
		}
		return Marshal.GetDelegateForFunctionPointer(procAddress, typeof(T)) as T;
	}

	private void TryAddAuraFieldTarget(object instance, FieldInfo field, HashSet<uint> output)
	{
		if (instance == null || field == null)
		{
			return;
		}
		try
		{
			object value = field.GetValue(instance);
			if (TryConvertAuraOwnerId(value, out var ownerNetId))
			{
				output.Add(ownerNetId);
			}
		}
		catch (Exception ex)
		{
			auraLastError = "Field read failed: " + ex.Message;
		}
	}

	private void TryAddAuraContainerTargets(object instance, FieldInfo field, HashSet<uint> output)
	{
		if (instance == null || field == null)
		{
			return;
		}
		try
		{
			object value = field.GetValue(instance);
			AddAuraOwnerTargetsFromUnknownContainer(value, output);
		}
		catch (Exception ex)
		{
			auraLastError = "Container read failed: " + ex.Message;
		}
	}

	private void TryAddAuraPropertyTarget(object instance, PropertyInfo property, HashSet<uint> output)
	{
		if (instance == null || property == null || !property.CanRead || property.GetIndexParameters().Length != 0)
		{
			return;
		}
		try
		{
			object value = property.GetValue(instance, null);
			if (TryConvertAuraOwnerId(value, out var ownerNetId))
			{
				output.Add(ownerNetId);
			}
		}
		catch (Exception ex)
		{
			auraLastError = "Property read failed: " + ex.Message;
		}
	}

	private void TryAddAuraContainerTargets(object instance, PropertyInfo property, HashSet<uint> output)
	{
		if (instance == null || property == null || !property.CanRead || property.GetIndexParameters().Length != 0)
		{
			return;
		}
		try
		{
			object value = property.GetValue(instance, null);
			AddAuraOwnerTargetsFromUnknownContainer(value, output);
		}
		catch (Exception ex)
		{
			auraLastError = "Property container read failed: " + ex.Message;
		}
	}

	private void TryAddAuraTargetsFromCandidateMembers(object interactSystem, HashSet<uint> output)
	{
		for (int i = 0; i < auraInteractTargetCandidateFields.Length; i++)
		{
			TryAddAuraContainerTargets(interactSystem, auraInteractTargetCandidateFields[i], output);
		}
		for (int j = 0; j < auraInteractTargetCandidateProperties.Length; j++)
		{
			TryAddAuraContainerTargets(interactSystem, auraInteractTargetCandidateProperties[j], output);
		}
	}

	private void TryCollectAuraOwnerTargetsViaTargetLists(object interactSystem, HashSet<uint> output)
	{
		TryCollectAuraOwnerTargetsViaMonoManagedLists(interactSystem, output);
		if (output.Count <= 0)
		{
			TryCollectAuraOwnerTargetsViaInteractSystemTargetList(interactSystem, output);
			if (output.Count == 0)
			{
				TryCollectAuraOwnerTargetsViaEntityHelperTargetList(output);
			}
		}
	}

	private void TryCollectAuraOwnerTargetsViaMonoManagedLists(object interactSystem, HashSet<uint> output)
	{
		if (output.Count > 0 || auraMonoRuntimeInvoke == null || auraMonoStringNew == null || !AttachAuraMonoThread())
		{
			return;
		}
		IntPtr auraMonoUInt64ListObject = GetAuraMonoUInt64ListObject();
		if (!(auraMonoUInt64ListObject == IntPtr.Zero))
		{
			IntPtr auraMonoInteractSystemInstance = GetAuraMonoInteractSystemInstance();
			if ((!(auraMonoInteractSystemInstance != IntPtr.Zero) || !auraMonoInteractGetTargetListMethodViaClass(out var methodPtr) || !TryPopulateAuraOwnerTargetsFromMonoListCall(methodPtr, auraMonoInteractSystemInstance, auraMonoUInt64ListObject, output, "Mono InteractSystem.GetInteractTargetList")) && auraMonoEntityHelperGetTargetListMethodViaClass(out var methodPtr2))
			{
				TryPopulateAuraOwnerTargetsFromMonoListCall(methodPtr2, IntPtr.Zero, auraMonoUInt64ListObject, output, "Mono EntityHelper.GetPlayerInteractTargetList");
			}
		}
	}

	private void TryCollectAuraOwnerTargetsViaMonoAdvancedFallbacks(HashSet<uint> output)
	{
		if (output.Count <= 0)
		{
			IntPtr auraMonoInteractSystemInstance = GetAuraMonoInteractSystemInstance();
			if (!(auraMonoInteractSystemInstance == IntPtr.Zero) && !TryCollectAuraOwnerTargetsViaMonoSelectPriorityArray(auraMonoInteractSystemInstance, output))
			{
				TryCollectAuraOwnerTargetsViaMonoLookAtDecisions(auraMonoInteractSystemInstance, output);
			}
		}
	}

	private unsafe bool TryCollectAuraOwnerTargetsViaMonoSelectPriorityArray(IntPtr interactObj, HashSet<uint> output)
	{
		if (interactObj == IntPtr.Zero || auraMonoInteractSystemClassPtr == IntPtr.Zero || auraMonoInteractSelectPriorityLengthFieldPtr == IntPtr.Zero || auraMonoInteractSelectPriorityInfoArrayFieldPtr == IntPtr.Zero || auraMonoFieldGetValue == null || auraMonoArrayLength == null || auraMonoClassVtable == null || auraMonoFieldStaticGetValue == null)
		{
			return false;
		}
		int num = 0;
		auraMonoFieldGetValue(interactObj, auraMonoInteractSelectPriorityLengthFieldPtr, (IntPtr)(&num));
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] Mono _selectPriorityLength=" + num);
		}
		if (num <= 0)
		{
			return false;
		}
		IntPtr intPtr = auraMonoClassVtable(auraMonoRootDomain, auraMonoInteractSystemClassPtr);
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		IntPtr zero = IntPtr.Zero;
		auraMonoFieldStaticGetValue(intPtr, auraMonoInteractSelectPriorityInfoArrayFieldPtr, (IntPtr)(&zero));
		if (zero == IntPtr.Zero)
		{
			return false;
		}
		ulong val = auraMonoArrayLength(zero).ToUInt64();
		int num2 = Math.Min(num, (int)Math.Min(val, 32uL));
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] Mono _selectPriorityInfoArray length=" + val);
		}
		for (int i = 0; i < num2; i++)
		{
			IntPtr auraMonoArrayValue = GetAuraMonoArrayValue(zero, i);
			if (auraMonoArrayValue == IntPtr.Zero)
			{
				if (auraFarmDebugLogs && i < 3)
				{
					MelonLogger.Msg("[AuraFarm] Mono _selectPriorityInfoArray[" + i + "] GetValue returned null.");
				}
				continue;
			}
			if (auraMonoSelectPriorityInfoShapeFieldPtr == IntPtr.Zero && auraMonoObjectGetClass != null && auraMonoClassGetFieldFromName != null)
			{
				IntPtr intPtr2 = auraMonoObjectGetClass(auraMonoArrayValue);
				if (intPtr2 != IntPtr.Zero)
				{
					auraMonoSelectPriorityInfoShapeFieldPtr = auraMonoClassGetFieldFromName(intPtr2, "shape");
				}
			}
			if (auraMonoSelectPriorityInfoShapeFieldPtr == IntPtr.Zero)
			{
				continue;
			}
			IntPtr zero2 = IntPtr.Zero;
			auraMonoFieldGetValue(auraMonoArrayValue, auraMonoSelectPriorityInfoShapeFieldPtr, (IntPtr)(&zero2));
			if (zero2 == IntPtr.Zero)
			{
				continue;
			}
			if (auraMonoDynamicLevelObjectGetUniqueIdMethodPtr == IntPtr.Zero && auraMonoObjectGetClass != null && auraMonoClassGetMethodFromName != null)
			{
				IntPtr intPtr3 = auraMonoObjectGetClass(zero2);
				if (intPtr3 != IntPtr.Zero)
				{
					auraMonoDynamicLevelObjectGetUniqueIdMethodPtr = auraMonoClassGetMethodFromName(intPtr3, "GetUniqueId", 0);
				}
			}
			if (auraMonoDynamicLevelObjectGetUniqueIdMethodPtr == IntPtr.Zero)
			{
				continue;
			}
			IntPtr exc = IntPtr.Zero;
			IntPtr intPtr4 = auraMonoRuntimeInvoke(auraMonoDynamicLevelObjectGetUniqueIdMethodPtr, zero2, IntPtr.Zero, ref exc);
			if (exc != IntPtr.Zero || intPtr4 == IntPtr.Zero || auraMonoObjectUnbox == null)
			{
				continue;
			}
			IntPtr intPtr5 = auraMonoObjectUnbox(intPtr4);
			if (intPtr5 == IntPtr.Zero)
			{
				continue;
			}
			ulong num3 = *(ulong*)(void*)intPtr5;
			if (num3 != 0L)
			{
				int count = output.Count;
				RegisterAuraTargetFromLevelObjectId(output, num3, "MonoSelectPriority[" + i + "]");
				if (output.Count > count && auraFarmDebugLogs && i < 3)
				{
					MelonLogger.Msg("[AuraFarm] Mono _selectPriorityInfoArray[" + i + "] levelObjectId=" + num3);
				}
			}
		}
		return output.Count > 0;
	}

	private unsafe bool TryCollectAuraOwnerTargetsViaMonoLookAtDecisions(IntPtr interactObj, HashSet<uint> output)
	{
		if (interactObj == IntPtr.Zero || auraMonoInteractGetPlayerMethodPtr == IntPtr.Zero || auraMonoLocalPlayerLookDecisionsFieldPtr == IntPtr.Zero || auraMonoLocalPlayerLookInteractTargetClassPtr == IntPtr.Zero || auraMonoLocalPlayerLookTargetListFieldPtr == IntPtr.Zero || auraMonoFieldGetValue == null || auraMonoArrayLength == null)
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoInteractGetPlayerMethodPtr, interactObj, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero)
		{
			return false;
		}
		IntPtr zero = IntPtr.Zero;
		auraMonoFieldGetValue(intPtr, auraMonoLocalPlayerLookDecisionsFieldPtr, (IntPtr)(&zero));
		if (zero == IntPtr.Zero)
		{
			return false;
		}
		ulong val = auraMonoArrayLength(zero).ToUInt64();
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] Mono _lookAtDecisions length=" + val);
		}
		for (int i = 0; i < (int)Math.Min(val, 32uL); i++)
		{
			IntPtr auraMonoArrayValue = GetAuraMonoArrayValue(zero, i);
			if (auraMonoArrayValue == IntPtr.Zero || auraMonoObjectGetClass == null)
			{
				continue;
			}
			IntPtr intPtr2 = auraMonoObjectGetClass(auraMonoArrayValue);
			if (intPtr2 == IntPtr.Zero || intPtr2 != auraMonoLocalPlayerLookInteractTargetClassPtr)
			{
				continue;
			}
			IntPtr zero2 = IntPtr.Zero;
			auraMonoFieldGetValue(auraMonoArrayValue, auraMonoLocalPlayerLookTargetListFieldPtr, (IntPtr)(&zero2));
			if (!(zero2 == IntPtr.Zero))
			{
				TryPopulateAuraOwnerTargetsFromMonoTargetListObject(zero2, output, "Mono LocalPlayerLookInteractTarget");
				if (output.Count > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool auraMonoInteractGetTargetListMethodViaClass(out IntPtr methodPtr)
	{
		methodPtr = IntPtr.Zero;
		if (auraMonoInteractSystemClassPtr == IntPtr.Zero || auraMonoClassGetMethodFromName == null)
		{
			return false;
		}
		methodPtr = auraMonoClassGetMethodFromName(auraMonoInteractSystemClassPtr, "GetInteractTargetList", 1);
		return methodPtr != IntPtr.Zero;
	}

	private bool auraMonoEntityHelperGetTargetListMethodViaClass(out IntPtr methodPtr)
	{
		methodPtr = IntPtr.Zero;
		IntPtr intPtr = FindAuraMonoImage(new string[2] { "XDTLevelAndEntity", "XDTLevelAndEntity.dll" });
		if (intPtr == IntPtr.Zero || auraMonoClassFromName == null || auraMonoClassGetMethodFromName == null)
		{
			return false;
		}
		IntPtr intPtr2 = auraMonoClassFromName(intPtr, "XDTLevelAndEntity.Utils", "EntityHelper");
		if (intPtr2 == IntPtr.Zero)
		{
			return false;
		}
		methodPtr = auraMonoClassGetMethodFromName(intPtr2, "GetPlayerInteractTargetList", 1);
		return methodPtr != IntPtr.Zero;
	}

	private unsafe bool TryPopulateAuraOwnerTargetsFromMonoListCall(IntPtr methodPtr, IntPtr obj, IntPtr listObj, HashSet<uint> output, string label)
	{
		if (methodPtr == IntPtr.Zero || listObj == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return false;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = listObj;
		IntPtr intPtr = auraMonoRuntimeInvoke(methodPtr, obj, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero)
		{
			auraLastError = label + " threw.";
			return false;
		}
		int value = 0;
		if (intPtr != IntPtr.Zero)
		{
			TryUnboxMonoInt32(intPtr, out value);
		}
		int auraMonoUInt64ListCount = GetAuraMonoUInt64ListCount(listObj);
		int num = ((auraMonoUInt64ListCount > 0) ? auraMonoUInt64ListCount : value);
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] " + label + " returnedCount=" + value + " listCount=" + auraMonoUInt64ListCount);
		}
		if (num <= 0)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			ulong auraMonoUInt64ListItem = GetAuraMonoUInt64ListItem(listObj, i);
			if (auraMonoUInt64ListItem != 0L)
			{
				int count = output.Count;
				RegisterAuraTargetFromLevelObjectId(output, auraMonoUInt64ListItem, label + "[" + i + "]");
				if (output.Count > count && auraFarmDebugLogs && i < 3)
				{
					MelonLogger.Msg("[AuraFarm] " + label + "[" + i + "] levelObjectId=" + auraMonoUInt64ListItem);
				}
			}
		}
		return output.Count > 0;
	}

	private void TryPopulateAuraOwnerTargetsFromMonoTargetListObject(IntPtr listObj, HashSet<uint> output, string label)
	{
		if (listObj == IntPtr.Zero)
		{
			return;
		}
		CacheAuraMonoUInt64ListAccessors(listObj);
		int auraMonoUInt64ListCount = GetAuraMonoUInt64ListCount(listObj);
		if (auraFarmDebugLogs)
		{
			MelonLogger.Msg("[AuraFarm] " + label + " listCount=" + auraMonoUInt64ListCount);
		}
		for (int i = 0; i < auraMonoUInt64ListCount; i++)
		{
			ulong auraMonoUInt64ListItem = GetAuraMonoUInt64ListItem(listObj, i);
			if (auraMonoUInt64ListItem != 0L)
			{
				int count = output.Count;
				RegisterAuraTargetFromLevelObjectId(output, auraMonoUInt64ListItem, label + "[" + i + "]");
				if (output.Count > count && auraFarmDebugLogs && i < 3)
				{
					MelonLogger.Msg("[AuraFarm] " + label + "[" + i + "] levelObjectId=" + auraMonoUInt64ListItem);
				}
			}
		}
	}

	private unsafe IntPtr GetAuraMonoUInt64ListObject()
	{
		if (!AttachAuraMonoThread() || auraMonoStringNew == null || auraMonoRuntimeInvoke == null || auraMonoTypeGetTypeMethodPtr == IntPtr.Zero || auraMonoActivatorCreateInstanceMethodPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		IntPtr intPtr = auraMonoStringNew(auraMonoRootDomain, "System.Collections.Generic.List`1[System.UInt64]");
		if (intPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = intPtr;
		IntPtr intPtr2 = auraMonoRuntimeInvoke(auraMonoTypeGetTypeMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero || intPtr2 == IntPtr.Zero)
		{
			auraLastError = "Mono Type.GetType(List<UInt64>) returned null.";
			return IntPtr.Zero;
		}
		exc = IntPtr.Zero;
		*ptr = intPtr2;
		IntPtr intPtr3 = auraMonoRuntimeInvoke(auraMonoActivatorCreateInstanceMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero || intPtr3 == IntPtr.Zero)
		{
			auraLastError = "Mono Activator.CreateInstance(List<UInt64>) returned null.";
			return IntPtr.Zero;
		}
		CacheAuraMonoUInt64ListAccessors(intPtr3);
		return intPtr3;
	}

	private unsafe IntPtr GetAuraMonoSelectPriorityInfoListObject()
	{
		if (!AttachAuraMonoThread() || auraMonoStringNew == null || auraMonoRuntimeInvoke == null || auraMonoTypeGetTypeMethodPtr == IntPtr.Zero || auraMonoActivatorCreateInstanceMethodPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		if (auraMonoSelectPriorityListClassPtr != IntPtr.Zero && auraMonoObjectNew != null)
		{
			try
			{
				IntPtr intPtr = auraMonoObjectNew(auraMonoRootDomain, auraMonoSelectPriorityListClassPtr);
				if (intPtr != IntPtr.Zero)
				{
					if (auraMonoRuntimeObjectInit != null)
					{
						auraMonoRuntimeObjectInit(intPtr);
					}
					CacheAuraMonoSelectPriorityListAccessors(intPtr);
					return intPtr;
				}
			}
			catch
			{
			}
		}
		string[] array = new string[2] { "System.Collections.Generic.List`1[[XDTLevelAndEntity.BaseSystem.InteractSystem.SelectPriorityInfo, XDTDataAndProtocol]]", "System.Collections.Generic.List`1[[XDTLevelAndEntity.BaseSystem.InteractSystem.SelectPriorityInfo, XDTLevelAndEntity]]" };
		for (int i = 0; i < array.Length; i++)
		{
			IntPtr intPtr2 = auraMonoStringNew(auraMonoRootDomain, array[i]);
			if (intPtr2 == IntPtr.Zero)
			{
				continue;
			}
			IntPtr exc = IntPtr.Zero;
			IntPtr* ptr = stackalloc IntPtr[1];
			*ptr = intPtr2;
			IntPtr intPtr3 = auraMonoRuntimeInvoke(auraMonoTypeGetTypeMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
			if (exc != IntPtr.Zero || intPtr3 == IntPtr.Zero)
			{
				continue;
			}
			exc = IntPtr.Zero;
			*ptr = intPtr3;
			IntPtr intPtr4 = auraMonoRuntimeInvoke(auraMonoActivatorCreateInstanceMethodPtr, IntPtr.Zero, (IntPtr)ptr, ref exc);
			if (!(exc != IntPtr.Zero) && !(intPtr4 == IntPtr.Zero))
			{
				if (auraMonoObjectGetClass != null)
				{
					auraMonoSelectPriorityListClassPtr = auraMonoObjectGetClass(intPtr4);
				}
				CacheAuraMonoSelectPriorityListAccessors(intPtr4);
				return intPtr4;
			}
		}
		return IntPtr.Zero;
	}

	private void CacheAuraMonoSelectPriorityListAccessors(IntPtr listObj)
	{
		if (listObj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null)
		{
			return;
		}
		IntPtr intPtr = auraMonoObjectGetClass(listObj);
		if (!(intPtr == IntPtr.Zero))
		{
			if (auraMonoSelectPriorityListClassPtr == IntPtr.Zero)
			{
				auraMonoSelectPriorityListClassPtr = intPtr;
			}
			if (auraMonoSelectPriorityListCountMethodPtr == IntPtr.Zero)
			{
				auraMonoSelectPriorityListCountMethodPtr = auraMonoClassGetMethodFromName(intPtr, "get_Count", 0);
			}
			if (auraMonoSelectPriorityListGetItemMethodPtr == IntPtr.Zero)
			{
				auraMonoSelectPriorityListGetItemMethodPtr = auraMonoClassGetMethodFromName(intPtr, "get_Item", 1);
			}
			if (auraMonoSelectPriorityListClearMethodPtr == IntPtr.Zero)
			{
				auraMonoSelectPriorityListClearMethodPtr = auraMonoClassGetMethodFromName(intPtr, "Clear", 0);
			}
		}
	}

	private int GetAuraMonoSelectPriorityListCount(IntPtr listObj)
	{
		if (listObj == IntPtr.Zero || auraMonoSelectPriorityListCountMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return 0;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoSelectPriorityListCountMethodPtr, listObj, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero)
		{
			return 0;
		}
		TryUnboxMonoInt32(intPtr, out var value);
		return value;
	}

	private unsafe IntPtr GetAuraMonoSelectPriorityListItem(IntPtr listObj, int index)
	{
		if (listObj == IntPtr.Zero || auraMonoSelectPriorityListGetItemMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return IntPtr.Zero;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (IntPtr)(&index);
		return auraMonoRuntimeInvoke(auraMonoSelectPriorityListGetItemMethodPtr, listObj, (IntPtr)ptr, ref exc);
	}

	private void CacheAuraMonoUInt64ListAccessors(IntPtr listObj)
	{
		if (listObj == IntPtr.Zero || auraMonoObjectGetClass == null || auraMonoClassGetMethodFromName == null)
		{
			return;
		}
		IntPtr intPtr = auraMonoObjectGetClass(listObj);
		if (!(intPtr == IntPtr.Zero))
		{
			if (auraMonoUInt64ListCountMethodPtr == IntPtr.Zero)
			{
				auraMonoUInt64ListCountMethodPtr = auraMonoClassGetMethodFromName(intPtr, "get_Count", 0);
			}
			if (auraMonoUInt64ListGetItemMethodPtr == IntPtr.Zero)
			{
				auraMonoUInt64ListGetItemMethodPtr = auraMonoClassGetMethodFromName(intPtr, "get_Item", 1);
			}
			if (auraMonoUInt64ListClearMethodPtr == IntPtr.Zero)
			{
				auraMonoUInt64ListClearMethodPtr = auraMonoClassGetMethodFromName(intPtr, "Clear", 0);
			}
		}
	}

	private int GetAuraMonoUInt64ListCount(IntPtr listObj)
	{
		if (listObj == IntPtr.Zero || auraMonoUInt64ListCountMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return 0;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoUInt64ListCountMethodPtr, listObj, IntPtr.Zero, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero)
		{
			return 0;
		}
		TryUnboxMonoInt32(intPtr, out var value);
		return value;
	}

	private unsafe ulong GetAuraMonoUInt64ListItem(IntPtr listObj, int index)
	{
		if (listObj == IntPtr.Zero || auraMonoUInt64ListGetItemMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return 0uL;
		}
		IntPtr exc = IntPtr.Zero;
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (IntPtr)(&index);
		IntPtr intPtr = auraMonoRuntimeInvoke(auraMonoUInt64ListGetItemMethodPtr, listObj, (IntPtr)ptr, ref exc);
		if (exc != IntPtr.Zero || intPtr == IntPtr.Zero || auraMonoObjectUnbox == null)
		{
			return 0uL;
		}
		IntPtr intPtr2 = auraMonoObjectUnbox(intPtr);
		if (intPtr2 == IntPtr.Zero)
		{
			return 0uL;
		}
		return *(ulong*)(void*)intPtr2;
	}

	private IntPtr GetAuraMonoArrayObjectItem(IntPtr arrayObj, int index)
	{
		if (arrayObj == IntPtr.Zero || auraMonoArrayAddrWithSize == null)
		{
			return IntPtr.Zero;
		}
		IntPtr intPtr = auraMonoArrayAddrWithSize(arrayObj, IntPtr.Size, (UIntPtr)(ulong)index);
		if (!(intPtr == IntPtr.Zero))
		{
			return Marshal.ReadIntPtr(intPtr);
		}
		return IntPtr.Zero;
	}

	private IntPtr GetAuraMonoInteractSystemInstance()
	{
		if (auraMonoInteractGetInstanceMethodPtr == IntPtr.Zero || auraMonoRuntimeInvoke == null)
		{
			return IntPtr.Zero;
		}
		if (!AttachAuraMonoThread())
		{
			return IntPtr.Zero;
		}
		IntPtr exc = IntPtr.Zero;
		return auraMonoRuntimeInvoke(auraMonoInteractGetInstanceMethodPtr, IntPtr.Zero, IntPtr.Zero, ref exc);
	}

	private void TryCollectAuraOwnerTargetsViaInteractSystemTargetList(object interactSystem, HashSet<uint> output)
	{
		if (interactSystem == null || auraInteractSystemGetTargetListMethod == null)
		{
			return;
		}
		try
		{
			object obj = CreateListArgumentForMethod(auraInteractSystemGetTargetListMethod);
			if (obj != null)
			{
				auraInteractSystemGetTargetListMethod.Invoke(interactSystem, new object[1] { obj });
				TryAddOwnerTargetsFromLevelObjectIdList(obj, output);
			}
		}
		catch (Exception ex)
		{
			auraLastError = "GetInteractTargetList failed: " + ex.Message;
		}
	}

	private void TryCollectAuraOwnerTargetsViaEntityHelperTargetList(HashSet<uint> output)
	{
		if (auraEntityHelperGetTargetListMethod == null)
		{
			return;
		}
		try
		{
			object obj = CreateListArgumentForMethod(auraEntityHelperGetTargetListMethod);
			if (obj != null)
			{
				auraEntityHelperGetTargetListMethod.Invoke(null, new object[1] { obj });
				TryAddOwnerTargetsFromLevelObjectIdList(obj, output);
			}
		}
		catch (Exception ex)
		{
			auraLastError = "EntityHelper.GetPlayerInteractTargetList failed: " + ex.Message;
		}
	}

	private object CreateListArgumentForMethod(MethodInfo method)
	{
		if (method == null)
		{
			return null;
		}
		ParameterInfo[] parameters = method.GetParameters();
		if (parameters == null || parameters.Length != 1)
		{
			return null;
		}
		Type parameterType = parameters[0].ParameterType;
		if (parameterType == null)
		{
			return null;
		}
		try
		{
			return Activator.CreateInstance(parameterType);
		}
		catch
		{
			try
			{
				return CreateFallbackUlongListInstance(parameterType);
			}
			catch
			{
				return null;
			}
		}
	}

	private object CreateFallbackUlongListInstance(Type targetType)
	{
		if (targetType == null)
		{
			return null;
		}
		Type type = (targetType.IsGenericType ? targetType.GetGenericTypeDefinition() : null);
		if (type != null && type.FullName != null && type.FullName.IndexOf("List", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			Type[] genericArguments = targetType.GetGenericArguments();
			if (genericArguments != null && genericArguments.Length == 1 && IsIntegerLikeType(genericArguments[0]))
			{
				return Activator.CreateInstance(targetType);
			}
		}
		return null;
	}

	private bool IsIntegerLikeType(Type type)
	{
		if (type == null)
		{
			return false;
		}
		if (!(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(int)))
		{
			return type == typeof(long);
		}
		return true;
	}

	private void TryAddOwnerTargetsFromLevelObjectIdList(object listObj, HashSet<uint> output)
	{
		if (listObj == null || !(listObj is IEnumerable enumerable))
		{
			return;
		}
		foreach (object item in enumerable)
		{
			if (TryConvertAuraLevelObjectId(item, out var id))
			{
				RegisterAuraTargetFromLevelObjectId(output, id, "ManagedLevelObjectList");
			}
		}
	}

	private bool TryConvertAuraLevelObjectId(object value, out ulong id)
	{
		id = 0uL;
		if (value == null)
		{
			return false;
		}
		if (value is ulong)
		{
			id = (ulong)value;
			return id != 0;
		}
		if (value is uint)
		{
			id = (uint)value;
			return id != 0;
		}
		if (value is long num && num > 0)
		{
			id = (ulong)num;
			return true;
		}
		if (value is int num2 && num2 > 0)
		{
			id = (uint)num2;
			return true;
		}
		try
		{
			id = Convert.ToUInt64(value);
			return id != 0;
		}
		catch
		{
			return false;
		}
	}

	private bool TryResolveOwnerIdFromLevelObjectId(ulong levelObjectId, out uint ownerId)
	{
		ownerId = 0u;
		if (levelObjectId == 0L || auraEntityHelperGetLevelObjectOwnerMethod == null)
		{
			return false;
		}
		try
		{
			object value = auraEntityHelperGetLevelObjectOwnerMethod.Invoke(null, new object[1] { levelObjectId });
			return TryConvertAuraOwnerId(value, out ownerId);
		}
		catch
		{
			return false;
		}
	}

	private void AddAuraOwnerTargetsFromUnknownContainer(object container, HashSet<uint> output)
	{
		if (container == null)
		{
			return;
		}
		if (container is IEnumerable enumerable)
		{
			{
				foreach (object item in enumerable)
				{
					TryAddAuraOwnerTargetFromUnknown(item, output);
				}
				return;
			}
		}
		PropertyInfo propertyQuiet = GetPropertyQuiet(container.GetType(), "Keys");
		if (!(propertyQuiet != null) || !(propertyQuiet.GetValue(container, null) is IEnumerable enumerable2))
		{
			return;
		}
		foreach (object item2 in enumerable2)
		{
			TryAddAuraOwnerTargetFromUnknown(item2, output);
		}
	}

	private void TryAddAuraOwnerTargetFromUnknown(object item, HashSet<uint> output)
	{
		if (item == null)
		{
			return;
		}
		if (TryConvertAuraOwnerId(item, out var ownerNetId))
		{
			output.Add(ownerNetId);
			return;
		}
		Type type = item.GetType();
		PropertyInfo propertyQuiet = GetPropertyQuiet(type, "Key");
		if (propertyQuiet != null)
		{
			object value = propertyQuiet.GetValue(item, null);
			if (TryConvertAuraOwnerId(value, out ownerNetId))
			{
				output.Add(ownerNetId);
				return;
			}
		}
		FieldInfo fieldQuiet = GetFieldQuiet(type, "key");
		if (fieldQuiet != null)
		{
			object value2 = fieldQuiet.GetValue(item);
			if (TryConvertAuraOwnerId(value2, out ownerNetId))
			{
				output.Add(ownerNetId);
			}
		}
	}

	private bool TryConvertAuraOwnerId(object value, out uint ownerNetId)
	{
		ownerNetId = 0u;
		if (value == null)
		{
			return false;
		}
		try
		{
			if (value is uint)
			{
				ownerNetId = (uint)value;
				return ownerNetId != 0;
			}
			if (value is int num)
			{
				if (num > 0)
				{
					ownerNetId = (uint)num;
					return true;
				}
				return false;
			}
			if (value is ulong num2)
			{
				if (num2 != 0 && num2 <= uint.MaxValue)
				{
					ownerNetId = (uint)num2;
					return true;
				}
				return false;
			}
			if (value is long num3)
			{
				if (num3 > 0 && num3 <= uint.MaxValue)
				{
					ownerNetId = (uint)num3;
					return true;
				}
				return false;
			}
			if (value is short num4)
			{
				if (num4 > 0)
				{
					ownerNetId = (uint)num4;
					return true;
				}
				return false;
			}
			if (value is byte b)
			{
				if (b > 0)
				{
					ownerNetId = b;
					return true;
				}
				return false;
			}
			if (value is string && uint.TryParse((string)value, out var result) && result != 0)
			{
				ownerNetId = result;
				return true;
			}
			PropertyInfo propertyInfo = GetPropertyQuiet(value.GetType(), "ownerNetId") ?? GetPropertyQuiet(value.GetType(), "OwnerNetId") ?? GetPropertyQuiet(value.GetType(), "netId") ?? GetPropertyQuiet(value.GetType(), "NetId");
			if (propertyInfo != null)
			{
				object value2 = propertyInfo.GetValue(value, null);
				return TryConvertAuraOwnerId(value2, out ownerNetId);
			}
		}
		catch
		{
		}
		return false;
	}

	private Type FindTypeByName(string fullName, string expectedNamespace, string shortName)
	{
		Type type = FindTypeInLikelyAssemblies(fullName, expectedNamespace, shortName);
		if (type != null)
		{
			return type;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (!IsAuraExcludedAssembly(assembly) && IsAuraPreferredAssembly(assembly))
			{
				type = FindTypeInAssembly(assembly, fullName, expectedNamespace, shortName);
				if (type != null)
				{
					return type;
				}
			}
		}
		foreach (Assembly assembly2 in assemblies)
		{
			if (!IsAuraExcludedAssembly(assembly2))
			{
				type = FindTypeInAssembly(assembly2, fullName, expectedNamespace, shortName);
				if (type != null)
				{
					return type;
				}
			}
		}
		return null;
	}

	private Type FindTypeBySignature(string classNameFragment, string preferredAssemblyFragment, bool requireResourceMethods, bool requireInteractMembers)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (IsAuraExcludedAssembly(assembly) || !IsAuraPreferredAssembly(assembly))
			{
				continue;
			}
			string name = assembly.GetName().Name;
			if (string.IsNullOrEmpty(preferredAssemblyFragment) || name.IndexOf(preferredAssemblyFragment, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Type type = FindTypeBySignatureInAssembly(assembly, classNameFragment, requireResourceMethods, requireInteractMembers);
				if (type != null)
				{
					return type;
				}
			}
		}
		foreach (Assembly assembly2 in assemblies)
		{
			if (!IsAuraExcludedAssembly(assembly2) && IsAuraPreferredAssembly(assembly2))
			{
				Type type2 = FindTypeBySignatureInAssembly(assembly2, classNameFragment, requireResourceMethods, requireInteractMembers);
				if (type2 != null)
				{
					return type2;
				}
			}
		}
		foreach (Assembly assembly3 in assemblies)
		{
			if (!IsAuraExcludedAssembly(assembly3))
			{
				Type type3 = FindTypeBySignatureInAssembly(assembly3, classNameFragment, requireResourceMethods, requireInteractMembers);
				if (type3 != null)
				{
					return type3;
				}
			}
		}
		return null;
	}

	private Type FindTypeInLikelyAssemblies(string fullName, string expectedNamespace, string shortName)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (!IsAuraExcludedAssembly(assembly) && IsAuraPreferredAssembly(assembly))
			{
				Type type = FindTypeInAssembly(assembly, fullName, expectedNamespace, shortName);
				if (type != null)
				{
					return type;
				}
			}
		}
		foreach (Assembly assembly2 in assemblies)
		{
			if (!IsAuraExcludedAssembly(assembly2))
			{
				Type type2 = FindTypeInAssembly(assembly2, fullName, expectedNamespace, shortName);
				if (type2 != null)
				{
					return type2;
				}
			}
		}
		return null;
	}

	private Type FindTypeBySignatureInAssembly(Assembly assembly, string classNameFragment, bool requireResourceMethods, bool requireInteractMembers)
	{
		Type[] array = null;
		try
		{
			array = assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			array = ex.Types;
		}
		catch
		{
			return null;
		}
		if (array == null)
		{
			return null;
		}
		foreach (Type type in array)
		{
			if (!(type == null) && (type.Name.IndexOf(classNameFragment, StringComparison.OrdinalIgnoreCase) >= 0 || (type.FullName != null && type.FullName.IndexOf(classNameFragment, StringComparison.OrdinalIgnoreCase) >= 0)) && NameMatchesShortType(type.Name, classNameFragment))
			{
				if (requireResourceMethods && HasAuraResourceSignature(type))
				{
					return type;
				}
				if (requireInteractMembers && HasAuraInteractSignature(type))
				{
					return type;
				}
				if (!requireResourceMethods && !requireInteractMembers)
				{
					return type;
				}
			}
		}
		return null;
	}

	private Type FindTypeInAssembly(Assembly assembly, string fullName, string expectedNamespace, string shortName)
	{
		try
		{
			Type type = assembly.GetType(fullName, throwOnError: false);
			if (type != null)
			{
				return type;
			}
		}
		catch
		{
		}
		Type[] array = null;
		try
		{
			array = assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			array = ex.Types;
		}
		catch
		{
			return null;
		}
		if (array == null)
		{
			return null;
		}
		foreach (Type type2 in array)
		{
			if (!(type2 == null))
			{
				if (string.Equals(type2.FullName, fullName, StringComparison.Ordinal))
				{
					return type2;
				}
				if (FullNameMatches(type2.FullName, fullName))
				{
					return type2;
				}
				if (!string.IsNullOrEmpty(type2.FullName) && type2.FullName.EndsWith("." + fullName, StringComparison.Ordinal))
				{
					return type2;
				}
				if (!string.IsNullOrEmpty(expectedNamespace) && NamespaceMatches(type2.Namespace, expectedNamespace) && NameMatchesShortType(type2.Name, shortName))
				{
					return type2;
				}
				if (!string.IsNullOrEmpty(expectedNamespace) && !string.IsNullOrEmpty(type2.Namespace) && type2.Namespace.EndsWith("." + expectedNamespace, StringComparison.Ordinal) && NameMatchesShortType(type2.Name, shortName))
				{
					return type2;
				}
			}
		}
		return null;
	}

	private bool HasAuraResourceSignature(Type candidate)
	{
		if (!NameMatchesShortType(candidate.Name, "ResourceProtocolManager"))
		{
			return false;
		}
		MethodInfo methodQuiet = GetMethodQuiet(candidate, "SendPickBushCommand", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[1] { typeof(uint) });
		MethodInfo methodQuiet2 = GetMethodQuiet(candidate, "SendAttackTreeCommand", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, new Type[2]
		{
			typeof(uint),
			typeof(bool)
		});
		if (!(methodQuiet != null))
		{
			return methodQuiet2 != null;
		}
		return true;
	}

	private bool HasAuraInteractSignature(Type candidate)
	{
		if (!NameMatchesShortType(candidate.Name, "InteractSystem"))
		{
			return false;
		}
		MethodInfo methodInfo = GetMethodQuiet(candidate, "get_Instance", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
		if (methodInfo == null)
		{
			PropertyInfo propertyQuiet = GetPropertyQuiet(candidate, "Instance");
			if (propertyQuiet != null)
			{
				methodInfo = propertyQuiet.GetGetMethod(nonPublic: true);
			}
		}
		if (methodInfo == null)
		{
			methodInfo = GetMethodQuiet(candidate, "GetInstance", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes) ?? GetMethodQuiet(candidate, "get_Singleton", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes);
		}
		if (methodInfo == null)
		{
			PropertyInfo propertyInfo = GetPropertyQuiet(candidate, "Singleton") ?? GetPropertyQuiet(candidate, "singleton");
			if (propertyInfo != null)
			{
				methodInfo = propertyInfo.GetGetMethod(nonPublic: true);
			}
		}
		if (methodInfo == null)
		{
			return false;
		}
		bool flag = GetFieldQuiet(candidate, "_currentSelectTarget") != null || GetPropertyQuiet(candidate, "CurrentSelectTarget") != null || GetPropertyQuiet(candidate, "currentSelectTarget") != null;
		bool flag2 = GetFieldQuiet(candidate, "_focusLevelObjects") != null || GetPropertyQuiet(candidate, "FocusLevelObjects") != null || GetPropertyQuiet(candidate, "focusLevelObjects") != null;
		bool flag3 = GetFieldQuiet(candidate, "_selected") != null || GetPropertyQuiet(candidate, "Selected") != null || GetPropertyQuiet(candidate, "selected") != null;
		if (!flag && !flag2 && !flag3)
		{
			RefreshAuraInteractCandidateMembers(candidate);
			if (auraInteractTargetCandidateFields.Length == 0)
			{
				return auraInteractTargetCandidateProperties.Length != 0;
			}
			return true;
		}
		return flag || flag2 || flag3;
	}

	private void RefreshAuraInteractCandidateMembers()
	{
		RefreshAuraInteractCandidateMembers(auraInteractSystemType);
	}

	private void RefreshAuraInteractCandidateMembers(Type interactType)
	{
		if (interactType == null)
		{
			auraInteractTargetCandidateFields = Array.Empty<FieldInfo>();
			auraInteractTargetCandidateProperties = Array.Empty<PropertyInfo>();
			return;
		}
		List<FieldInfo> list = new List<FieldInfo>();
		FieldInfo[] fields = interactType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!(fieldInfo == null) && IsAuraInteractCandidateName(fieldInfo.Name))
			{
				list.Add(fieldInfo);
			}
		}
		List<PropertyInfo> list2 = new List<PropertyInfo>();
		PropertyInfo[] properties = interactType.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!(propertyInfo == null) && propertyInfo.CanRead && propertyInfo.GetIndexParameters().Length == 0 && IsAuraInteractCandidateName(propertyInfo.Name))
			{
				list2.Add(propertyInfo);
			}
		}
		auraInteractTargetCandidateFields = list.ToArray();
		auraInteractTargetCandidateProperties = list2.ToArray();
	}

	private bool IsAuraInteractCandidateName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (name.IndexOf("target", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("select", StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf("focus", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return name.IndexOf("interact", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private MethodInfo GetMethodQuiet(Type type, string name, BindingFlags flags, Type[] parameterTypes)
	{
		if (type == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		return type.GetMethod(name, flags | BindingFlags.FlattenHierarchy, null, parameterTypes ?? Type.EmptyTypes, null);
	}

	private MethodInfo GetMethodByNameAndParamCountQuiet(Type type, string name, int paramCount)
	{
		if (type == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
		foreach (MethodInfo methodInfo in methods)
		{
			if (string.Equals(methodInfo.Name, name, StringComparison.Ordinal))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters != null && parameters.Length == paramCount)
				{
					return methodInfo;
				}
			}
		}
		return null;
	}

	private bool FullNameMatches(string candidateFullName, string expectedFullName)
	{
		if (string.IsNullOrEmpty(candidateFullName) || string.IsNullOrEmpty(expectedFullName))
		{
			return false;
		}
		if (string.Equals(candidateFullName, expectedFullName, StringComparison.Ordinal))
		{
			return true;
		}
		return string.Equals(StripIl2CppPrefix(candidateFullName), expectedFullName, StringComparison.Ordinal);
	}

	private bool NamespaceMatches(string candidateNamespace, string expectedNamespace)
	{
		if (string.IsNullOrEmpty(candidateNamespace) || string.IsNullOrEmpty(expectedNamespace))
		{
			return false;
		}
		if (string.Equals(candidateNamespace, expectedNamespace, StringComparison.Ordinal))
		{
			return true;
		}
		return string.Equals(StripIl2CppPrefix(candidateNamespace), expectedNamespace, StringComparison.Ordinal);
	}

	private bool NameMatchesShortType(string candidateName, string expectedName)
	{
		if (string.IsNullOrEmpty(candidateName) || string.IsNullOrEmpty(expectedName))
		{
			return false;
		}
		if (string.Equals(candidateName, expectedName, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return string.Equals(StripIl2CppPrefix(candidateName), expectedName, StringComparison.OrdinalIgnoreCase);
	}

	private string StripIl2CppPrefix(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		if (!value.StartsWith("Il2Cpp", StringComparison.Ordinal))
		{
			return value;
		}
		return value.Substring("Il2Cpp".Length);
	}

	private PropertyInfo GetPropertyQuiet(Type type, string name)
	{
		if (type == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		return type.GetProperty(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
	}

	private FieldInfo GetFieldQuiet(Type type, string name)
	{
		if (type == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		return type.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
	}

	private bool IsAuraPreferredAssembly(Assembly assembly)
	{
		string name = assembly.GetName().Name;
		for (int i = 0; i < auraPreferredAssemblyNameFragments.Length; i++)
		{
			if (name.IndexOf(auraPreferredAssemblyNameFragments[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAuraExcludedAssembly(Assembly assembly)
	{
		string name = assembly.GetName().Name;
		for (int i = 0; i < auraExcludedAssemblyNamePrefixes.Length; i++)
		{
			if (name.StartsWith(auraExcludedAssemblyNamePrefixes[i], StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private float DrawAuraFarmSection(int startY)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		int num = startY;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Scan Interval: " + auraScanInterval.ToString("F2") + "s");
		num += 22;
		auraScanInterval = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), auraScanInterval, 0.05f, 2f);
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Per Target Cooldown: " + auraPerTargetCooldown.ToString("F2") + "s");
		num += 22;
		auraPerTargetCooldown = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), auraPerTargetCooldown, 0.05f, 2f);
		num += 30;
		GUI.Label(new Rect(20f, (float)num, 260f, 20f), "Warmup Delay: " + auraEnableWarmup.ToString("F1") + "s");
		num += 22;
		auraEnableWarmup = DrawAccentSlider(new Rect(20f, (float)num, 260f, 20f), auraEnableWarmup, 0f, 5f);
		num += 30;
		auraFarmDebugLogs = DrawSwitchToggle(new Rect(20f, (float)num, 260f, 25f), auraFarmDebugLogs, "Debug Logs");
		num += 30;
		string text = (string.IsNullOrEmpty(auraLastError) ? "None" : auraLastError);
		GUI.Label(new Rect(20f, (float)num, 520f, 50f), "Last Error: " + text);
		num += 60;
		GUI.Label(new Rect(20f, (float)num, 420f, 54f), "Aura Farm uses net-based runtime methods.\nPrimary flow is owner target resolution -> protocol commands.\nInput-key fallback is disabled.");
		return (float)num + 62f;
	}
}
