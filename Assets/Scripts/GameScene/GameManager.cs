using System;
using System.Collections;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Default,
        PlayingAnimation,
        EscapeMenu,
        ShopMenu,
        ContractMenu
    }

    public CameraManager cameraManager;
    public CanvasManager canvasManager;
    public TrainManager trainManager;
    public StationPath stationPath;
    public StationSelection stationSelection;
    public PlayerManager playerManager;
    public ShopManager shopManager;
    public ContractManager contractManager;
    public PassengerGenerator passengerGenerator;
    public TriggerEffectHandler triggerEffectHandler;
    public DragManager dragManager;
    public ParticleEffectSpawner fxSpawner;
    public StationGenerator stationGenerator;
    public BGScroller bgScroller;
    public MapGrid mapGrid;

    int upgradeCurrencyGain;
    int baseUpgradeCurrencyGain = 10;
    public int GetBaseCurrencyGain()
    {
        return baseUpgradeCurrencyGain;
    }
    public float currencyGainMult = 1;

    int quotaAmount;
    int baseQuota;
    public int GetBaseQuota()
    {
        return baseQuota;
    }
    public float quotaMult = 1;
    int startingQuota = 5;

    InputAction map;

    GameState prevState;
    GameState state = GameState.Default;

    [SerializeField] TextMeshProUGUI clockText;
    public ClockTime dayClock;
    public float clockTimer = 0.0f;
    [SerializeField] float clockSpeed = 10;

    [SerializeField] TextMeshProUGUI dayText;
    public int dayNum = 1;

    public bool mouseOverUI;

    public float trainMoveSimSpeed = 1;
    public float animationSimSpeed = 1;

    public int loopNum = 0;
    public int totalLoops = 2;

    bool atStart = true;


    private static GameManager _instance;

    public static GameManager Instance { get { return _instance; } }


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        cameraManager = FindFirstObjectByType<CameraManager>();
        canvasManager = FindFirstObjectByType<CanvasManager>();
        trainManager = FindFirstObjectByType<TrainManager>();
        playerManager = FindFirstObjectByType<PlayerManager>();
        shopManager = FindFirstObjectByType<ShopManager>();
        contractManager = FindFirstObjectByType<ContractManager>();
        passengerGenerator = FindFirstObjectByType<PassengerGenerator>();
        triggerEffectHandler = FindFirstObjectByType<TriggerEffectHandler>();
        dragManager = FindFirstObjectByType<DragManager>();
        fxSpawner = FindFirstObjectByType<ParticleEffectSpawner>();
        stationGenerator = FindFirstObjectByType<StationGenerator>(); 
        mapGrid = FindFirstObjectByType<MapGrid>();
        bgScroller = FindFirstObjectByType<BGScroller>();


        dayNum = 1;
        dayClock = new ClockTime(6 * 60, 24 * 60);
        state = GameState.Default;
        prevState = GameState.Default;
        upgradeCurrencyGain = baseUpgradeCurrencyGain;

        map = InputSystem.actions.FindAction("Map");
        map.Enable();

        baseQuota = startingQuota;

        if (RunBuffData.selectedConductor != null)
        {
            Debug.Log(RunBuffData.selectedConductor.name);

        }
        else
        {
            Debug.Log("NO CONDUCTOR SELECTED");
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasManager.UpdateQuotaText(baseQuota);
    }

    // Update is called once per frame
    void Update()
    {
        HandleInputs();
    }

    void HandleInputs()
    {
        mouseOverUI = EventSystem.current.IsPointerOverGameObject();

        if (map.WasPressedThisFrame())
        {
            ToggleShop();
        }
    }


    public IEnumerator LoopComplete()
    {
        if (atStart)
        {
            atStart = false;
            bgScroller.GenerateScreenTiles(mapGrid.trainTrack, trainManager.forwards);
            yield return StartCoroutine(LeaveStation());
            yield break;
        }

        loopNum += 1;

        if (loopNum == totalLoops)
        {
            yield return StartCoroutine(EndDay());
        }
        else
        {
            //Do the animation

            trainManager.FlipDir();
            bgScroller.GenerateScreenTiles(mapGrid.trainTrack, trainManager.forwards);
            yield return StartCoroutine(LeaveStation());
        }

        yield return null;
    }

    public void ToggleShop()
    {
        if(state != GameState.ShopMenu)
        {
            prevState = state;
            state = GameState.ShopMenu;
        }
        else
        {
            state = prevState;
        }

        
        shopManager.toggle(state == GameState.ShopMenu);

        //canvasManager.SetCanvasMode(state);
    }
    public void ToggleContractMenu()
    {
        if (state != GameState.ContractMenu)
        {
            prevState = state;
            state = GameState.ContractMenu;
        }
        else
        {
            state = prevState;
        }

        canvasManager.SetCanvasMode(state);
    }

    public void SetupContractMenu()
    {
        contractManager.Setup();
    }



    public void NextStation()
    {
        //check for no passengers ready to disembark 
        //StartCoroutine(GoToNextStation());
        if (trainManager.stopped)
        {
            StartCoroutine(LeaveStation());
        }
    }

    public void PrepareStation(Station station)
    {
        stationPath.ClearStation(station);
        stationPath.GenerateStation(station);
    }

    public IEnumerator EnterStation(Station station)
    {
        prevState = state;
        state = GameState.PlayingAnimation;


        //yield return StartCoroutine(trainManager.SimulateEnterStation());

        Station curStation = station;

        yield return StartCoroutine(trainManager.SimulatePassengerEffects(curStation));

        if (HasOverrideEffect("StationEnter", curStation.GetType()))
        {
            yield return new WaitForSeconds(1f / animationSimSpeed);
            yield return StartCoroutine(curStation.StationEnter());
        }

        if (triggerEffectHandler.enterStationEffects.Count > 0)
        {
            yield return new WaitForSeconds(1f / animationSimSpeed);
            yield return StartCoroutine(triggerEffectHandler.TriggerOnEnterStation(curStation));
        }

        prevState = state;
        state = GameState.Default;
    }

    public bool HasOverrideEffect(string methodName, Type classType)
    {
        MethodInfo methodInfo = classType.GetMethod(methodName);

        if (methodInfo == null)
        {
            Debug.Log($"{methodName} not found in {classType.Name}");
            return false;
        }

        return methodInfo != methodInfo.GetBaseDefinition();
    }

    public IEnumerator EndDay()
    {

        prevState = state;
        state = GameState.PlayingAnimation;

        trainManager.stopped = true;
        SetupUpgradeStation();

        //stationPath.GenerateUpgradeStation();
        //yield return StartCoroutine(trainManager.SimulateEnterStation());

        trainManager.DecrimentContractDays();
        canvasManager.OpenEndOfDayOverviewPopup();
        canvasManager.SetupEndOfDayData(quotaAmount, playerManager.GetPositive());
        playerManager.UpdateMoney(upgradeCurrencyGain);


        prevState = state;
        state = GameState.Default;

        yield return null;

    }

    public IEnumerator Sacrifice()
    {

        yield return null;
    }


    public void SetupUpgradeStation()
    {
        //stationSelection.RandomizeStationSelect();
        //GenerateStationChoices();
        Debug.Log("complete");
        shopManager.SetUp();

        //ToggleShop(); // change later
    }

    public void NextDay()
    {
        StartCoroutine(StartNextDay());
    }

    public IEnumerator StartNextDay()
    {
        ToggleContractMenu();
        QuotaIncreaseFunction();


        dayNum++;
        clockTimer = 0.0f;
        loopNum = 0;
        atStart = true;

        yield return null;
        //yield return StartCoroutine(LeaveStation());
    }

    public IEnumerator LeaveStation()
    {
        prevState = state;
        state = GameState.PlayingAnimation;

        yield return StartCoroutine(trainManager.SimulateLeaveStation());

        prevState = state;
        state = GameState.Default;
        yield return null;
    }

    void QuotaIncreaseFunction()
    {
        if(baseQuota == 0)
        {
            baseQuota = startingQuota;
        }
        else
        {
            baseQuota = GetNextBaseQuota();
        }

        quotaAmount = (int)(baseQuota * quotaMult);
        canvasManager.UpdateQuotaText(quotaAmount);
    }

    public int GetNextBaseQuota()
    {
        return baseQuota + (int)Mathf.Log(baseQuota);
    }

    public void UpdateQuotaMult(float amount)
    {
        quotaMult += amount;
        quotaAmount = (int)(baseQuota * quotaMult); 
        canvasManager.UpdateQuotaText(quotaAmount);
    }

    public void UpdateCurrencyMult(float amount)
    {
        currencyGainMult += amount;
        upgradeCurrencyGain = (int)(baseUpgradeCurrencyGain * currencyGainMult);
    }

    bool QuotaReached()
    {
        return quotaAmount < playerManager.GetPositive();
    }

    public bool CanRecieveInput()
    {
        return state != GameState.PlayingAnimation;
    }

}
