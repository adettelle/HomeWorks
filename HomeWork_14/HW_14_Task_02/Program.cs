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
using static HW_14_Task_02.Program;

namespace HW_14_Task_02
{
    public enum DeviceType
    {
        Door,
        Light,
        Thermostat
    }
    // Делегат для события изменения состояния любого устройства
    public delegate void DeviceStateHandler(DeviceType typeDevice, string newState, DateTime time); // string
    internal class Program
    {


        static void Main(string[] args)
        {
            SmartHomeSystem smartHome = new SmartHomeSystem();
            smartHome.DeviceStateChanged += (DeviceType deviceType, string newState, DateTime time) =>
            {
                Console.WriteLine($"[{time:HH:mm:ss}] {deviceType}: {newState}");

                if (deviceType == DeviceType.Door && newState == "Open") // "Door locked"
                {
                    smartHome.TurnOnLight();
                    smartHome.SetTemperature(23);
                }
                else if (deviceType == DeviceType.Door && newState == "Closed") // "Door locked"
                {
                    smartHome.TurnOffLight();
                    smartHome.SetTemperature(18);
                }

            };

            smartHome.TurnOnLight();
            smartHome.TurnOffLight();
            Console.WriteLine();
            smartHome.UnlockDoor();
            smartHome.LockDoor();
        }
    }

    public class SmartHomeSystem
    {
        private bool Light;
        private int Thermostat;
        private bool DoorSensor;

        public void TurnOnLight()
        {
            Light = true;
            DeviceStateChanged?.Invoke(DeviceType.Light, "On", DateTime.Now); // "Light"
        }
        public void TurnOffLight()
        {
            Light = false;
            DeviceStateChanged?.Invoke(DeviceType.Light, "Off", DateTime.Now);
        }
        public void SetTemperature(int newTemp)
        {
            Thermostat = newTemp;
            DeviceStateChanged?.Invoke(DeviceType.Thermostat, Thermostat.ToString(), DateTime.Now); // "Thermostat"
        }
        public void LockDoor()
        {
            DoorSensor = true;
            DeviceStateChanged?.Invoke(DeviceType.Door, "Closed", DateTime.Now); //"Door locked"
        }
        public void UnlockDoor()
        {
            DoorSensor = false;
            DeviceStateChanged?.Invoke(DeviceType.Door, "Open", DateTime.Now);
        }

        // Событие, срабатывающее при изменении состояния любого устройства
        public event DeviceStateHandler DeviceStateChanged;
    }
}
