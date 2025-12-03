using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;

namespace HorrorGameWPF
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private int health = 100;
        private int fear = 0;
        private int batteries = 2;
        private int medkits = 1;
        private int steps = 0;
        private Random random = new Random();
        private string fullMessage = "Вы проснулись в заброшенном здании...\nНужно найти выход!";
        private string displayedMessage = "";
        private string roomDescription = "Заброшенный коридор";

        private bool isTrapVisible = false;
        private bool isScareVisible = false;
        private bool isHealVisible = false;
        private bool isSafeVisible = false;
        private DispatcherTimer typingTimer;
        private int typingIndex = 0;

        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand MoveCommand { get; }
        public ICommand TurnLeftCommand { get; }
        public ICommand TurnRightCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand UseBatteryCommand { get; }
        public ICommand UseMedkitCommand { get; }
        public ICommand RestCommand { get; }

        public GameViewModel()
        {
            MoveCommand = new RelayCommand(() => StartTyping("Вы двинулись вперед...", MoveAction));
            TurnLeftCommand = new RelayCommand(() => StartTyping("Вы повернули налево...", TurnLeftAction));
            TurnRightCommand = new RelayCommand(() => StartTyping("Вы повернули направо...", TurnRightAction));
            SearchCommand = new RelayCommand(() => StartTyping("Вы ищете предметы...", SearchItems));
            UseBatteryCommand = new RelayCommand(UseBattery);
            UseMedkitCommand = new RelayCommand(UseMedkit);
            RestCommand = new RelayCommand(() => StartTyping("Вы пытаетесь отдохнуть...", Rest));

            InitializeTypingTimer();
            StartTyping(fullMessage, null);
        }

        private void InitializeTypingTimer()
        {
            typingTimer = new DispatcherTimer();
            typingTimer.Interval = TimeSpan.FromMilliseconds(30);
            typingTimer.Tick += (s, e) =>
            {
                if (typingIndex < fullMessage.Length)
                {
                    displayedMessage += fullMessage[typingIndex];
                    typingIndex++;
                    OnPropertyChanged(nameof(Message));
                }
                else
                {
                    typingTimer.Stop();
                }
            };
        }

        private void StartTyping(string newMessage, Action actionAfterTyping = null)
        {
            if (typingTimer.IsEnabled)
                typingTimer.Stop();

            fullMessage = newMessage;
            displayedMessage = "";
            typingIndex = 0;
            OnPropertyChanged(nameof(Message));

            typingTimer.Start();

            if (actionAfterTyping != null)
            {
                Task.Run(async () =>
                {
                    while (typingTimer.IsEnabled)
                        await Task.Delay(100);

                    actionAfterTyping.Invoke();
                });
            }
        }

        private async Task TypeMessage(string message)
        {
            displayedMessage = "";
            OnPropertyChanged(nameof(Message));

            foreach (char c in message)
            {
                displayedMessage += c;
                OnPropertyChanged(nameof(Message));
                await Task.Delay(40);
            }
        }

        private void MoveAction()
        {
            if (Health <= 0 || Fear >= 100 || Steps >= 20)
            {
                CheckGameOver();
                return;
            }

            Steps++;
            ClearIndicators();

            string[] rooms = {
                "Длинный темный коридор",
                "Заброшенная библиотека",
                "Разрушенная лаборатория",
                "Подвал с плесенью",
                "Чердак с паутиной",
                "Тупик с граффити",
                "Зал с эхом шагов",
                "Комната с разбитой мебелью",
                "Лестница в неизвестность",
                "Коридор с протекающим потолком"
            };

            RoomDescription = rooms[random.Next(rooms.Length)];

            int eventChance = random.Next(1, 101);

            if (eventChance <= 30)
            {
                DarkRoom();
            }
            else if (eventChance <= 55)
            {
                Trap();
            }
            else if (eventChance <= 80)
            {
                Scare();
            }
            else if (eventChance <= 90)
            {
                FindHealing();
            }
            else
            {
                SafeRoom();
            }

            CheckGameOver();
        }

        private void TurnLeftAction()
        {
            MoveAction();
        }

        private void TurnRightAction()
        {
            MoveAction();
        }

        public int Health
        {
            get => health;
            set { health = value; OnPropertyChanged(); }
        }

        public int Fear
        {
            get => fear;
            set { fear = value; OnPropertyChanged(); }
        }

        public int Batteries
        {
            get => batteries;
            set { batteries = value; OnPropertyChanged(); }
        }

        public int Medkits
        {
            get => medkits;
            set { medkits = value; OnPropertyChanged(); }
        }

        public int Steps
        {
            get => steps;
            set { steps = value; OnPropertyChanged(); }
        }

        public string Message => displayedMessage;

        public string RoomDescription
        {
            get => roomDescription;
            set { roomDescription = value; OnPropertyChanged(); }
        }

        public bool IsTrapVisible
        {
            get => isTrapVisible;
            set { isTrapVisible = value; OnPropertyChanged(); }
        }

        public bool IsScareVisible
        {
            get => isScareVisible;
            set { isScareVisible = value; OnPropertyChanged(); }
        }

        public bool IsHealVisible
        {
            get => isHealVisible;
            set { isHealVisible = value; OnPropertyChanged(); }
        }

        public bool IsSafeVisible
        {
            get => isSafeVisible;
            set { isSafeVisible = value; OnPropertyChanged(); }
        }

        private void DarkRoom()
        {
            IsScareVisible = true;
            StartTyping("Комната погружена во тьму! Страх нарастает...");
            Fear += 20;

            if (Batteries > 0)
            {
                Task.Delay(1500).ContinueWith(_ =>
                    StartTyping("\n\nИспользовать батарейку? (Нажмите кнопку 'Исп. батарейку')"));
            }
        }

        private void Trap()
        {
            IsTrapVisible = true;
            StartTyping("Вы наступили на ловушку! Получен урон.");
            Health -= 25;

            if (Health < 0) Health = 0;
        }

        private void Scare()
        {
            IsScareVisible = true;
            StartTyping("ВНЕЗАПНО ПЕРЕД ВАМИ ПОЯВИЛОСЬ ЧТО-ТО СТРАШНОЕ!");
            Fear += 35;
        }

        private void FindHealing()
        {
            IsHealVisible = true;
            int healType = random.Next(1, 101);

            if (healType <= 60)
            {
                int healAmount = random.Next(15, 30);
                Health += healAmount;
                if (Health > 100) Health = 100;
                StartTyping($"Вы нашли медицинские припасы! Здоровье +{healAmount}");
            }
            else
            {
                Medkits++;
                StartTyping("Вы нашли аптечку!");
            }
        }

        private void SafeRoom()
        {
            IsSafeVisible = true;
            StartTyping("Вы нашли тихую безопасную комнату.\nЗдесь можно отдохнуть.");
        }

        private void SearchItems()
        {
            if (Health <= 0 || Fear >= 100) return;

            Steps++;
            ClearIndicators();

            int chance = random.Next(1, 101);

            if (chance <= 40)
            {
                Batteries++;
                StartTyping("Вы нашли батарейку!");
            }
            else if (chance <= 60)
            {
                Medkits++;
                StartTyping("Вы нашли аптечку!");
            }
            else if (chance <= 75)
            {
                int healAmount = random.Next(10, 20);
                Health += healAmount;
                if (Health > 100) Health = 100;
                StartTyping($"Вы нашли бинты! Здоровье +{healAmount}");
            }
            else
            {
                StartTyping("Вы ничего не нашли...");
            }
        }

        private void UseBattery()
        {
            if (Batteries > 0)
            {
                Batteries--;
                Fear -= 20;
                if (Fear < 0) Fear = 0;
                StartTyping("Вы использовали батарейку. Свет включен! Страх уменьшен.");
            }
            else
            {
                StartTyping("У вас нет батареек!");
            }
        }

        private void UseMedkit()
        {
            if (Medkits > 0)
            {
                Medkits--;
                Health += 40;
                if (Health > 100) Health = 100;
                StartTyping("Вы использовали аптечку. Здоровье восстановлено!");
            }
            else
            {
                StartTyping("У вас нет аптечек!");
            }
        }

        private void Rest()
        {
            if (Health <= 0 || Fear >= 100) return;

            Steps++;
            ClearIndicators();

            if (Fear > 50)
            {
                StartTyping("Слишком страшно отдыхать здесь... Страх мешает вам расслабиться.");
                Fear += 5;
            }
            else
            {
                int healAmount = random.Next(10, 25);
                Health += healAmount;
                if (Health > 100) Health = 100;
                Fear -= 15;
                if (Fear < 0) Fear = 0;
                StartTyping($"Вы отдохнули. Здоровье +{healAmount}, страх уменьшен.");
            }
        }

        private void CheckGameOver()
        {
            if (Health <= 0)
            {
                StartTyping("ВЫ ПОГИБЛИ...\n\nИгра окончена.");
            }
            else if (Fear >= 100)
            {
                StartTyping("ВЫ СОШЛИ С УМА ОТ СТРАХА...\n\nИгра окончена.");
            }
            else if (Steps >= 20)
            {
                StartTyping("ПОБЕДА! ВЫ НАШЛИ ВЫХОД!\n\nВы спаслись из темных коридоров!");
            }
        }

        private void ClearIndicators()
        {
            IsTrapVisible = false;
            IsScareVisible = false;
            IsHealVisible = false;
            IsSafeVisible = false;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action execute;

        public event EventHandler CanExecuteChanged;

        public RelayCommand(Action execute)
        {
            this.execute = execute;
        }

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            execute?.Invoke();
        }
    }
}