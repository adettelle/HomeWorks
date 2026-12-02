// Реализуйте систему управления умным домом на C# с использованием событий.
// Система должна отслеживать изменения состояния устройств и уведомлять пользователя о важных событиях.

// 1. Класс SmartHomeSystem
// Должен содержать:
//    Список подключенных устройств (например, свет, термостат, дверные датчики)
//    Методы для управления устройствами:
//        TurnOnLight() / TurnOffLight()
//        SetTemperature(int newTemp)
//        LockDoor() / UnlockDoor()
//    Событие DeviceStateChanged, срабатывающее при изменении состояния любого устройства.

// 2. Событие DeviceStateChanged
// Должно передавать:
//    Тип устройства ("Light", "Thermostat", "Door")
//    Новое состояние (например, "On", "Off", "Locked", "Temperature set to 25°C")
//    Время изменения.

// 3. Подписка на события в Main

// Пример лога при работе программы:
// [14:30:00] Light: Включен
// [14:31:15] Thermostat: Температура изменена на 23°C
// [14:35:40] Door: Заблокирована
using static HW_14_Task_07.Program;

namespace HW_14_Task_07
{
    public enum DeviceType
    {
        Door,
        Light,
        Thermostat
    }
    // Делегат для события изменения состояния любого устройства
    public delegate void DeviceStateHandler(DeviceType typeDevice, string newState, DateTime time);


    // Данные события
    public class DeviceEventArgs : EventArgs
    {
        public DeviceType DeviceType { get; }
        public string NewState { get; }
        public DateTime ChangeTime { get; }

        public DeviceEventArgs(DeviceType deviceType, string newState)
        {
            DeviceType = deviceType;
            NewState = newState;
        }
    }

    public class SmartHomeSystem
    {
        public bool Light { get; private set; }
        public int Thermostat { get; private set; } = 20;
        public bool DoorClosed { get; private set; } = true;

        // Объявляем событие, срабатывающее при изменении состояния любого устройства
        public event EventHandler<DeviceEventArgs> DeviceStateChanged;

        // Метод для вызова события
        protected virtual void OnDeviceStateChanged(DeviceType deviceType, string newState)
        {
            DeviceStateChanged?.Invoke(this, new DeviceEventArgs(deviceType, newState));
        }
        public void TurnOnLight()
        {
            if (Light) return;

            Light = true;
            OnDeviceStateChanged(DeviceType.Light, "On");
            //DeviceStateChanged?.Invoke(DeviceType.Light, "On", DateTime.Now); // "Light"
        }
        public void TurnOffLight()
        {
            if (!Light) return;

            Light = false;
            OnDeviceStateChanged(DeviceType.Light, "Off");
            //DeviceStateChanged?.Invoke(DeviceType.Light, "Off", DateTime.Now);
        }
        public void SetTemperature(int newTemp)
        {
            if (Thermostat == newTemp) return;

            Thermostat = newTemp;
            OnDeviceStateChanged(DeviceType.Thermostat, $"Temperature is changed to {newTemp} °C.");
            //DeviceStateChanged?.Invoke(DeviceType.Thermostat, Thermostat.ToString(), DateTime.Now); // "Thermostat"
        }
        public void LockDoor()
        {
            if (DoorClosed) return;

            DoorClosed = true;
            OnDeviceStateChanged(DeviceType.Door, "Locked");
            //DeviceStateChanged?.Invoke(DeviceType.Door, "Closed", DateTime.Now); //"Door locked"
        }
        public void UnlockDoor()
        {
            if (!DoorClosed) return;

            DoorClosed = false;
            OnDeviceStateChanged(DeviceType.Door, "Unlocked");
            //DeviceStateChanged?.Invoke(DeviceType.Door, "Open", DateTime.Now);
        }
    }

    // ----------------------------------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            SmartHomeSystem smartHome = new SmartHomeSystem();

            smartHome.DeviceStateChanged += (sender, e) =>
            {
                Console.WriteLine($"[{e.ChangeTime:HH:mm:ss}] {e.DeviceType}: {e.NewState}");

                if (e.DeviceType == DeviceType.Door && e.NewState == "Unlocked")
                {
                    smartHome.TurnOnLight();
                    smartHome.SetTemperature(24);
                }
                else if (e.DeviceType == DeviceType.Door && e.NewState == "Locked")
                {
                    smartHome.TurnOffLight();
                    smartHome.SetTemperature(18);
                }
            };

            smartHome.TurnOnLight();
            smartHome.TurnOffLight();
            smartHome.SetTemperature(23);
            Console.WriteLine("-------");
            smartHome.UnlockDoor();
            Console.WriteLine("-------");
            smartHome.LockDoor();
        }
    }
}
