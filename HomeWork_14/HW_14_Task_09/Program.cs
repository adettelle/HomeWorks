// Система управления парковкой
// Реализуйте систему управления автоматической парковкой на C# с использованием событий.

//Система должна отслеживать въезд и выезд автомобилей, состояние шлагбаума
//и количество свободных парковочных мест.

//1. Класс ParkingSystem

//Должен содержать:
//- Общее количество парковочных мест.
//- Количество занятых мест.
//- Состояние шлагбаума (открыт или закрыт).

//Предусмотрите методы:
//CarEntered()
//CarExited()
//OpenBarrier()
//CloseBarrier()


//2. Событие ParkingStateChanged

//Создайте событие, которое будет срабатывать при изменении состояния парковки.

//Событие должно передавать:
//- Тип события (Car, Barrier, Parking).
//- Новое состояние.
//- Время изменения.
//Используйте собственный класс ParkingEventArgs, наследующий EventArgs.

//3. Подписка на события в Main

//Подпишитесь на событие и выводите информацию в консоль.

//4. Дополнительные условия 

//Реализуйте следующую логику:
//- Когда автомобиль въезжает, шлагбаум автоматически открывается.
//- После въезда автомобиля количество занятых мест увеличивается на 1.
//- После въезда шлагбаум автоматически закрывается.
//- Когда автомобиль выезжает, количество занятых мест уменьшается на 1.
//- Если свободных мест не осталось, новые автомобили не могут въехать.
//- Если парковка полностью заполнена, выводится предупреждение.

//Пример вывода:
//[14:00:00] Barrier: Open
//[14:00:02] Car: Entered
//[14:00:02] Parking: Occupied places: 1/5
//[14:00:03] Barrier: Closed
//[14:15:00] Barrier: Open
//[14:15:02] Car: Exited
//[14:15:02] Parking: Occupied places: 0/5
//[14:15:03] Barrier: Closed
using static HW_14_Task_09.Program;
namespace HW_14_Task_09
{
    public class ParkingSystem
    {
        public int ParkingSpot { get; private set; } = 2; // Общее количество парковочных мест
        public int OccupiedSpotValue { get; private set; } = 0; // Количество занятых мест
        public bool BarrierOpened { get; private set; } // Состояние шлагбаума (открыт или закрыт)

        public void CarEntered()
        {
            if (OccupiedSpotValue < ParkingSpot)
            {
                OpenBarrier();
                OccupiedSpotValue++;
                OnParkingStateChanged(DeviceType.Car, "Entered");
                OnParkingStateChanged(DeviceType.Parking, $"Occupied places: {OccupiedSpotValue}/{ParkingSpot}");
                CloseBarrier();
            }
            else
            {
                OnParkingStateChanged(DeviceType.Parking, "Parking is full");
                OnParkingStateChanged(DeviceType.Parking, $"Occupied places: {OccupiedSpotValue}/{ParkingSpot}");
            }
        }

        public void CarExited()
        {
            if (OccupiedSpotValue == 0) return;

            // 6. Сообщаем об изменении через `OnParkingStateChanged`.
            OpenBarrier();
            OnParkingStateChanged(DeviceType.Car, "Exited");
            OccupiedSpotValue--;
            if (ParkingSpot - OccupiedSpotValue == 1)
            {
                OnParkingStateChanged(DeviceType.Parking, "Parking has free spaces again");
            }
            OnParkingStateChanged(DeviceType.Parking, $"Occupied places: {OccupiedSpotValue}/{ParkingSpot}");
            CloseBarrier();
        }

        public void OpenBarrier()
        {
            if (BarrierOpened) return;

            BarrierOpened = true;
            OnParkingStateChanged(DeviceType.Barrier, "Open");
        }

        public void CloseBarrier()
        {
            if (!BarrierOpened) return;

            BarrierOpened = false;
            OnParkingStateChanged(DeviceType.Barrier, "Closed");
        }

        // 4. Объявляем событие, срабатывающее при изменении состояния любого устройства
        // используем стандартный делегат EventHandler,
        // который будет передавать отправителя и данные события.
        public event EventHandler<ParkingEventArgs> ParkingStateChanged;

        // Метод для вызова события
        public virtual void OnParkingStateChanged(DeviceType deviceType, string newState)
        {
            // 5. Вызов события ParkingStateChanged
            // здесь второй аргумент — информация о произошедшем событии
            // this - это экземпляр аквариума
            ParkingStateChanged?.Invoke(this, new ParkingEventArgs(deviceType, newState));
        }
    }

    public enum DeviceType
    {
        Parking,
        Car,
        Barrier

    }

    // 2/3. нам нужен один универсальный механизм уведомления, который сможет работать
    // со всеми тремя устройствами
    // для этого мы создаём класс аргументов события
    public class ParkingEventArgs : EventArgs
    {
        public DateTime ChangeTime { get; }
        public DeviceType Device { get; }
        public string NewState { get;  }

        public ParkingEventArgs(DeviceType device, string newState)
        {
            ChangeTime = DateTime.Now;
            Device = device;
            NewState = newState;
        }
    }

    // ------------------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            ParkingSystem parking = new ParkingSystem();
            // анонимная функция - это слушатель события event Listner или event handler
            parking.ParkingStateChanged += (sender, e) =>
            {
                Console.WriteLine($"[{e.ChangeTime:HH:mm:ss}] {e.Device}: {e.NewState}");
            };

            //parking.OpenBarrier();
            parking.CarEntered(); // car: 1
            Console.WriteLine();

            parking.CarEntered(); // car: 2
            Console.WriteLine();

            parking.CarEntered(); // 
            Console.WriteLine();

            parking.CarExited();
        }
    }
}
