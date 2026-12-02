// Система управления аквариумом
//Реализуйте систему управления умным аквариумом на C# с использованием событий.

//Система должна отслеживать изменения состояния оборудования аквариума
//и уведомлять пользователя о важных событиях.

//1. Класс AquariumSystem
//Должен содержать следующие устройства:
//- Освещение аквариума.
//- Обогреватель.
//- Фильтр.

//Предусмотрите методы управления:
//TurnOnLight()
//TurnOffLight()
//SetTemperature(int newTemp)
//TurnOnFilter()
//TurnOffFilter()


//2. Событие DeviceStateChanged
//Создайте событие, которое будет срабатывать при изменении состояния любого устройства.

//Событие должно передавать:
//- Тип устройства (Light, Heater, Filter).
//- Новое состояние (On, Off, Temperature set to 25°C).
//- Время изменения.
//Используйте собственный класс AquariumEventArgs, наследующий EventArgs.

//3. Подписка на события в Main

//Подпишитесь на событие и выводите информацию в консоль.

//4. Дополнительное условие

//Реализуйте автоматическую реакцию оборудования:
//- Если температура становится ниже 22°C, автоматически включается обогреватель.
//- Если температура становится выше 28°C, выводится предупреждение в консоль.
//- Если фильтр выключается, выводится сообщение: «Внимание! Фильтр аквариума отключен!».

//Пример вывода:
//[12:30:00] Heater: Temperature set to 20°C
//[12:30:00] Heater: On
//[12:31:15] Light: On
//[12:35:40] Filter: Off
//Внимание! Фильтр аквариума отключен!
using static HW_14_Task_08.Program;

namespace HW_14_Task_08
{
    public enum DeviceType
    {
        Light,
        Heater, // при включении обогревателя мы сообщаем о событии Heater
        Filter, 
        Thermostat // при изменении температуры мы сообщаем о событии Thermostat
    }

    // 2/3. нам нужен один универсальный механизм уведомления, который сможет работать
    // со всеми тремя устройствами
    // для этого мы создаём класс аргументов события
    public class AquariumEventArgs : EventArgs
    {
        public DeviceType DeviceType {  get; }
        public string NewState { get; }
        public DateTime ChangeTime { get; }

        public AquariumEventArgs(DeviceType deviceType, string newState)
        {
            DeviceType = deviceType;
            NewState = newState;
            ChangeTime = DateTime.Now;
        }
    }

    // 1. описываем состояние нашего аквариума
    public class AquariumSystem
    {
        public bool Light { get; private set; }
        public bool Heater { get; private set; }
        public int Temperature { get; private set; }
        public bool Filter { get; private set; }

        // 4. Объявляем событие, срабатывающее при изменении состояния любого устройства
        // используем стандартный делегат EventHandler,
        // который будет передавать отправителя и данные события.
        public event EventHandler<AquariumEventArgs> DeviceStateChanged;

        // Метод для вызова события
        protected virtual void OnDeviceStateChanged(DeviceType deviceType, string newState)
        {
            // 5. Вызов события DeviceStateChanged
            // здесь второй аргумент — информация о произошедшем событии
            // this - это экземпляр аквариума
            DeviceStateChanged?.Invoke(this, new AquariumEventArgs(deviceType, newState));
        }

        public void TurnOnLight()
        {
            if (Light) return;

            Light = true;
            // 6. Сообщаем об изменении через `OnDeviceStateChanged`.
            OnDeviceStateChanged(DeviceType.Light, "On");
        }

        public void TurnOffLight()
        {
            if (!Light) return;

            Light = false;
            // 6. Сообщаем об изменении через `OnDeviceStateChanged`.
            OnDeviceStateChanged(DeviceType.Light, "Off");
        }

        public void SetTemperature(int newTemp)
        {
            if (Temperature == newTemp) return;

            Temperature = newTemp;
            OnDeviceStateChanged(DeviceType.Thermostat, $"Temperature set to {newTemp}°C");
        }

        public void TurnOnFilter()
        {
            if (Filter) return;

            Filter = true;
            OnDeviceStateChanged(DeviceType.Filter, "On");
        }

        public void TurnOffFilter()
        {
            if (!Filter) return;

            Filter = false;
            OnDeviceStateChanged(DeviceType.Filter, "Off");
        }

        public void TurnOnHeater()
        {
            if (Heater) return;

            Filter = true;
            OnDeviceStateChanged(DeviceType.Heater, "On");
        }

        public void TurnOffHeater()
        {
            if (!Heater) return;

            Filter = false;
            OnDeviceStateChanged(DeviceType.Heater, "Off");
        }
    }

    // ------------------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            AquariumSystem aquarium = new AquariumSystem();

            // анонимная функция - это слушатель события event Listner или event handler
            aquarium.DeviceStateChanged += (sender, e) =>
            {
                Console.WriteLine($"[{e.ChangeTime:HH:mm:ss}] {e.DeviceType}: {e.NewState}");

                if (e.DeviceType == DeviceType.Thermostat && aquarium.Temperature < 22 ) 
                {
                    aquarium.TurnOnHeater();
                }
                else if (e.DeviceType == DeviceType.Thermostat && aquarium.Temperature > 28)
                {
                    Console.WriteLine($"Temperature is {aquarium.Temperature}");
                }
                else if (e.DeviceType == DeviceType.Filter && e.NewState == "Off")
                {
                    Console.WriteLine("Attention! The aquarium filter is disabled!");
                }
            };

            aquarium.SetTemperature(20);
            aquarium.TurnOnLight();
            aquarium.TurnOnHeater();
            aquarium.TurnOffFilter();
        }
    }
}
