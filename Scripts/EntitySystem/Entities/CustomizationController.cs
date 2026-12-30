public enum AppearanceField
    {
        Sex,
        Skin,
        Eyes,
        Clothing,
        Hair,
        HairColor,
        Action,
        Direction
    }

    [Serializable]
    public struct BodyPartTMP
    {
        public AppearanceField appearanceField;
        public TextMeshProUGUI bodyPartText;

        public void Update(AppearanceField field, string text)
        {
            if (appearanceField != field) return;
            bodyPartText.text = text.ToUpper();
        }
    }

    public class CustomizationController : MonoBehaviour, ISaveLoadReceiver
    {
        [SerializeField] private List<BodyPartTMP> appearanceFields;
        [SerializeField] private TMP_InputField nameInput;

        private HumanAppearanceController _appearanceController;

        private string _nameInput;
        private bool _changedName;

        private int _actionInt;
        private ToolMaterial _material = ToolMaterial.Wood;
        private FishingRodColor _color = FishingRodColor.Brown;
        private List<CharacterAction> _charActions = new();
        private event Action<AppearanceField, string> OnUpdate;
        private CharacterAction _currentAction;

        void Start()
        {
            _appearanceController = gameObject.AddComponent<HumanAppearanceController>();
            _appearanceController.Initialize();

            _charActions = new List<CharacterAction>()
            {
                new Idling(MotionState.Idle),
                new Idling(MotionState.Walking),
                new Idling(MotionState.Running),
                new Axe(_material).Action,
                new Pickaxe(_material).Action,
                new Shovel(_material).Action,
                new Hoe(_material).Action,
                new WateringCan(_material).Action,
                new FishingRod(_color).Action
            };
            foreach (var field in appearanceFields)
            {
                OnUpdate += field.Update;
            }

            LoadData();
            ChangeAction(0);

            _nameInput = nameInput.text;
        }

        private void OnActionTrigger(IActionTriggerEvent trigger)
        {
            if (trigger is ActionFinishedTrigger)
            {
                _appearanceController.UpdateAnimations(_currentAction);
            }
        }

        private HumanAppearance GetAppearance() => _appearanceController.Appearance;

        public void PlayerNameChanged()
        {
            if (_nameInput != nameInput.text)
            {
                _changedName = true;
            }
        }

        public void ChangeAction(int iterator)
        {
            _actionInt = (_actionInt + iterator) % _charActions.Count;
            if (_actionInt < 0) _actionInt = _charActions.Count - 1;

            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.Action,
                _charActions[_actionInt].MotionState != MotionState.None
                    ? _charActions[_actionInt].MotionState.ToString()
                    : _charActions[_actionInt].ActionKey);
        }

        public void ChangeDirection(int directionIndex)
        {
            Direction direction = (Direction)directionIndex;
            _appearanceController.UpdateDirection(direction);
            OnUpdate?.Invoke(AppearanceField.Direction, direction.ToString());
            UpdateAnimation();
        }

        private void UpdateAnimation()
        {
            _currentAction = _charActions[_actionInt];
            _currentAction.OnExternalTrigger += OnActionTrigger;
            _appearanceController.UpdateAnimations(_currentAction);
        }

        public void ChangeSex(int iterator)
        {
            Sex sex = EnumHandler(iterator, GetAppearance().data.sex);
            GetAppearance().data.sex = sex;
            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.Sex, sex.ToString());
        }

        public void ChangeBody(int iterator)
        {
            Body body = EnumHandler(iterator, GetAppearance().data.skin);
            GetAppearance().data.skin = body;
            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.Skin, body.ToString());
        }

        public void ChangeEyes(int iterator)
        {
            Eyes eyes = EnumHandler(iterator, GetAppearance().data.eyes);
            GetAppearance().data.eyes = eyes;
            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.Eyes, eyes.ToString());
        }

        public void ChangeClothing(int iterator)
        {
            Clothing clothing = EnumHandler(iterator, GetAppearance().data.clothing);
            GetAppearance().data.clothing = clothing;
            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.Clothing, clothing.ToString());
        }

        public void ChangeHair(int iterator)
        {
            Hair hair = EnumHandler(iterator, GetAppearance().data.hair);
            GetAppearance().data.hair = hair;
            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.Hair, hair.ToString());
        }

        public void ChangeHairColor(int iterator)
        {
            HairColor hairColor = EnumHandler(iterator, GetAppearance().data.hairColor);
            GetAppearance().data.hairColor = hairColor;
            UpdateAnimation();
            OnUpdate?.Invoke(AppearanceField.HairColor, hairColor.ToString());
        }

        private TEnum EnumHandler<TEnum>(int iterator, TEnum current) where TEnum : Enum
        {
            int numberOfSexes = Enum.GetNames(typeof(TEnum)).Length;
            int newSex = ((Convert.ToInt32(current) + iterator) % numberOfSexes + numberOfSexes) % numberOfSexes;
            return (TEnum)Enum.ToObject(typeof(TEnum), newSex);
        }

        private IEnumerator InvalidName()
        {
            ColorBlock fieldcolors = nameInput.colors;
            fieldcolors.normalColor = new Color(1f, 0.505f, 0.505f);
            nameInput.colors = fieldcolors;

            yield return new WaitForSeconds(0.5f);

            fieldcolors.normalColor = Color.white;
            nameInput.colors = fieldcolors;
        }

        private IEnumerator StartMainScene()
        {
            yield return new WaitForSeconds(0.2f);
            GameManager.Instance.LoadGame();
        }

        public SaveData SaveData(SaveData saveData)
        {
            bool shouldProceed = false;
            if (!string.IsNullOrEmpty(nameInput.text) && _changedName)
            {
                saveData.playerData.name = nameInput.text.Trim().ToUpper();
                shouldProceed = true;
            }

            else if (!string.IsNullOrEmpty(saveData.playerData.name))
            {
                shouldProceed = true;
            }
            else
            {
                StartCoroutine(InvalidName());
            }

            if (shouldProceed) StartCoroutine(StartMainScene());

            return saveData;
        }

        public void LoadData()
        {
            SaveData saveData = GameManager.Instance.GetSaveData();
            HumanAppearance appearance = ScriptableObject.CreateInstance<HumanAppearance>();
            if (saveData.playerData.appearance != null)
            {
                appearance.data = saveData.playerData.appearance;
            }

            _appearanceController.SetAppearance(appearance);

            if (!string.IsNullOrEmpty(saveData.playerData.name))
            {
                nameInput.text = saveData.playerData.name;
            }
        }
    }