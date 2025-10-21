using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace ПР_5____1_версия
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Использовать базовый класс Саr(машина), характеризуемый торговой маркой
        //(строка), числом цилиндров, мощностью. Разработать операции для определения
        // крутости машин.Машина считается круче, если у одной машины количество
        // цилиндров и мощность больше чем у другой машины или при равенстве одного из
        //параметров второй параметр больше. Разработать операцию увеличение мощности
        // на 1.
        public MainWindow()
        {
            InitializeComponent();
        }
        // Создаем экземпляр объекта класса (MYCar)
        MYCar car;
        MYCar car2;
        // Обработчик события кнопки "Показать информацию"
        private void btnShowInfo_Click(object sender, RoutedEventArgs e)
        {

            
            string info = ""; // Создаем пустую строку для дальнейшего хранения результатов
            // Проверка, созданы ли два автомобиля
            if(car==null && car2==null)
            {
                MessageBox.Show("Сначало создайте два автомобиля");
                return; // Выходим из метода

            }
            // Проверка, создан ли первый автомобиль
            if(car==null)
            {
                MessageBox.Show("Сначало создайте 1 автомобиль");
                return; // Выходим из метода
            }
            // Проверка, создан ли второй автомобиль
            if(car2==null)
            {
                MessageBox.Show("Сначало создайте 2 автомобиль");
                return; // Выходим из метода
            }

            info = info + " 1 автомобиль - " + car.Show() + " и 2 автомобиль - " + car2.Show();
            tbresult.Text = info.ToString();
            

        }
        // Обработчи события кнопки "Очистить результат"
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем все текстовые поля, дабы вручную их не очищать
            tbresult.Clear();
            tbinputbrand1.Clear();
            tbinputcylinders1.Clear();
            tbinputpower1.Clear();
            tbinputbrand2.Clear();
            tbunputcylinders2.Clear();
            tbinputpower2.Clear();


        }
        // Обработчик события кнопки "О программе"
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №5  , Волков Даниил ИСП-31, Использовать  базовый  класс  Саr  (машина),  характеризуемый  торговой  маркой (строка), числом цилиндров, мощностью. Разработать операции для определения крутости  машин.  Машина  считается  круче,  если  у  одной  машины  количество цилиндров и мощность больше чем у другой машины или при равенстве одного из параметров второй параметр больше. Разработать операцию увеличение мощности на 1.");
        }   
        // Обработчик события кнопки "Выход"
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
        // Обработчик события кнопки создать объект
        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {

            // Проверяем, что поле марки не пустое
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text))
            {
                MessageBox.Show("Введите марку автомобиля");
                return;
            }
            // Пытаемся преобразовать данные в числа
            if (int.TryParse(tbinputcylinders1.Text, out int cylinders) &&
                int.TryParse(tbinputpower1.Text, out int power))
            {
                try // Создаем новый объект автомобиля с введенными параметрами
                {
                    car = new MYCar(tbinputbrand1.Text, cylinders, power);
                    MessageBox.Show("Автомобиль создан успешно!"); // Сообщение об успехе
                }
                catch (ArgumentException ex) // Обрабатываем исключения (например, отрицательные числа)
                {
                    MessageBox.Show($"Ошибка создания автомобиля: {ex.Message}");
                }

            }
            // Если не удалось преобразовать
            else
            {
                MessageBox.Show("Введите корректные числовые значения");
            }
        }
        // Обработчик для установки только марки
        private void btnSetBrand_Click(object sender, RoutedEventArgs e)
        {
            if(car == null && car2==null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }
            if (car == null) // Проверка, существует ли автомобиль
            {
                MessageBox.Show("Сначала создайте 1 автомобиль");
                return;
            }
            if(car2==null)
            {
                MessageBox.Show("Сначало создайте 2 автомобиль");
                return;
            }
            // Проверка, что строки пустые
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text) && string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марки автомобилей");
                return;
            }


            try // Используем try-catch для обработки возможных исключений
            {

                // Вызываем метод SetParams для установки новых марок автомобилей
                car.SetParams(tbinputbrand1.Text);
                car2.SetParams(tbinputbrand2.Text);

                MessageBox.Show("Марки автомобилей успешно изменена!"); // Если все хорошо - выводим сообщение
                                                                       // Обновляем результат - показываем актуальную информацию об автомобиле

                
                //  Вызываем метод, который уже умеет показывать оба автомобиля
                btnShowInfo_Click(sender, e);
            }
            catch (Exception ex)

            {
                // Выводим сообщение об ошибке
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // Обработчик для установки марки и кол/ва цилиндров
        private void btnSetBrandCylinders_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба автомобиля создано
            if (car == null && car2 == null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }


            // Проверка, что 1 автомобиль создан
            if (car == null)
            {
                MessageBox.Show("Сначала создайте объект автомобиля!");
                return;
            }
            // Проверка, что 2 автомобиль создан
            if (car2 == null)
            {
                MessageBox.Show("Сначало создайте 2 автомобиль");
                return;
            }

            // Проверка, что строка пустая
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text))
            {
                MessageBox.Show("Введите марку автомобиля");
                return;
            }
            // Если не удалось преобразовать в целочисленный тип
            if (!int.TryParse(tbinputcylinders1.Text, out int cylinders) || !int.TryParse(tbunputcylinders2.Text, out int cylinders2))
            {
                // Выводим сообщение
                MessageBox.Show("Введите корректное количество цилиндров");
                return;
            }
            // Если в строке есть значение марки и кол/во цилиндров корректное
            try
            {
                // Вызываем метод SetParams для установки новой марки автомобиля и кол/ва цилиндров
                car.SetParams(tbinputbrand1.Text, cylinders);
                car2.SetParams(tbinputbrand2.Text, cylinders2);
                MessageBox.Show("Марка и количество цилиндров успешно изменены!");
                // Обновляем результат - показываем актуальную информацию об автомобиле
                //tbresult.Text = car.Show();
                //tbresult.Text = car2.Show();
                //  Вызываем метод, который уже умеет показывать оба автомобиля
                btnShowInfo_Click(sender, e);
            }
            // Если возникло исключение
            catch (ArgumentException ex)
            {
                // Выводим сообщение об ошибке
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        // Обработчик для установки всех параметров
        private void btnSetAll_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба автомобиля создано
            if (car == null && car2 == null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }


            // Проверка, что 1 автомобиль создан
            if (car == null)
            {
                MessageBox.Show("Сначала создайте объект автомобиля!");
                return;
            }
            // Проверка, что 2 автомобиль создан
            if (car2 == null)
            {
                MessageBox.Show("Сначало создайте 2 автомобиль");
                return;
            }


            
            // Проверка на ввод корректных марок
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text) || string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марки автомобилей");
                return;
            }
            // Проверка на ввод корректных значений
            if (!int.TryParse(tbinputcylinders1.Text, out int cylinders) ||
                !int.TryParse(tbinputpower1.Text, out int power) || !int.TryParse(tbunputcylinders2.Text, out int cylinders2) || !int.TryParse(tbinputpower2.Text, out int power2)) 
            {
                MessageBox.Show("Введите корректные числовые значения");
                return;
            }
            // Если значения корректные
            try
            {
                car.SetParams(tbinputbrand1.Text, cylinders, power);
                car2.SetParams(tbinputbrand2.Text, cylinders2, power2);
                MessageBox.Show("Все параметры автомобиля успешно изменены!");
                //tbresult.Text = car.Show();
                //  Вызываем метод, который уже умеет показывать оба автомобиля
                btnShowInfo_Click(sender, e);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        // Обработчик для установки кол/ва цилиндров и мощности
        private void btnSetCylindersPower_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба автомобиля создано
            if (car == null && car2 == null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }


            // Проверка, что 1 автомобиль создан
            if (car == null)
            {
                MessageBox.Show("Сначала создайте объект автомобиля!");
                return;
            }
            // Проверка, что 2 автомобиль создан
            if (car2 == null)
            {
                MessageBox.Show("Сначало создайте 2 автомобиль");
                return;
            }

            // Проверка, что данные некорректные
            if (!int.TryParse(tbinputcylinders1.Text, out int cylinders) ||
                !int.TryParse(tbinputpower1.Text, out int power) || !int.TryParse(tbunputcylinders2.Text, out int cylinders2) || !int.TryParse(tbinputpower2.Text, out int power2))
            {
                MessageBox.Show("Введите корректные числовые значения");
                return;
            }

            try
            {
                car.SetParams(cylinders, power);
                car2.SetParams(cylinders2, power2);
                MessageBox.Show("Количество цилиндров и мощность успешно изменены!");
                //tbresult.Text = car.Show();
                //  Вызываем метод, который уже умеет показывать оба автомобиля
                btnShowInfo_Click(sender, e);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        }
        // Обработчик для создания авто по умолчанию
        private void btnCreateDefault_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                car = new MYCar(); // Используем конструктор по умолчанию
                MessageBox.Show("Автомобиль по умолчанию создан успешно!\nМарка: Lada, Цилиндры: 4, Мощность: 90 л.с.");
                // Выводим данные в текстовое поле
                tbresult.Text = car.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания автомобиля: {ex.Message}");
            }
        }
        // Обработчик события "Очистить марки автомобилей"

        private void btnCleartbBrand_Click(object sender, RoutedEventArgs e)
        {
            tbinputbrand1.Clear();
            tbinputbrand2.Clear();
        }
        // Обработчик события "Очистить кол/во цилиндров автомобилей"

        private void btnCleartbCylinders_Click(object sender, RoutedEventArgs e)
        {
            tbinputcylinders1.Clear();
            tbunputcylinders2.Clear();
        }
        // Обработчик события "Очистить мощности автомобилей"
        private void btnCleartbPower_Click(object sender, RoutedEventArgs e)
        {
            tbinputpower1.Clear();
            tbinputpower2.Clear();
        }
        // Обработчик события "Создать второе авто"
        private void btnCreateCar2_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что строка пустая
            if (string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марку второго автомобиля");
                return;
            }
            // Проверка, что введенные числа корректные
            if (int.TryParse(tbunputcylinders2.Text, out int cylinders) &&
                int.TryParse(tbinputpower2.Text, out int power))
            {
                try
                {
                    // Создаем второй автомобиль
                    car2 = new MYCar(tbinputbrand2.Text, cylinders, power);
                    MessageBox.Show("Второй автомобиль создан успешно!"); // При успехе выводим это сообщение
                }
                catch (ArgumentException ex) // Если числа некорректные (отрицательные), выводим ошибку
                {
                    MessageBox.Show($"Ошибка создания автомобиля: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Введите корректные числовые значения");
            }
        }
        // Обработчик события "Увелечения мощности 2 авто
        private void btnincrease2_Click(object sender, RoutedEventArgs e)
        {
            if (car2 == null)
            {
                MessageBox.Show("Сначала создайте 2 авто");
                return;
            }
            car2++; // Увеличим мощность на  1
            MessageBox.Show("Мощность 2 автомобиля увеличина на 1 лс");
            //tbresult.Text = car.Show();
            //  Вызываем метод, который уже умеет показывать оба автомобиля
            btnShowInfo_Click(sender, e);
        }
        // Обработчик события "Увелечения мощности 1 авто"

        private void btnincrease_Click(object sender, RoutedEventArgs e)
        {
            if(car==null)
            {
                MessageBox.Show("Сначала создайте 1 авто");
                return;
            }
            car++; // Увеличим мощность на  1
            MessageBox.Show("Мощность 1 автомобиля увеличина на 1 лс");
            // tbresult.Text = car.Show();
            // Вызываем метод, который уже умеет показывать оба автомобиля
            btnShowInfo_Click(sender, e);

        }
        // Обработчик события "Увелечение мощности 2 автомобилей
        private void btnincreaseall_Click(object sender, RoutedEventArgs e)
        {
            if (car == null && car2==null)
            {
                MessageBox.Show("Сначала создайте 2 автомобиля");
                return;
            }
            car++;
            car2++;
            MessageBox.Show("Мощность двух автомобилей увеличина на 1 лс");
            // Вызываем метод, который уже умеет показывать оба автомобиля
            btnShowInfo_Click(sender, e);
        }
        // Обработчик события сравнение автомобилей
        private void btncompare_Click(object sender, RoutedEventArgs e)
        {
            if(car==null && car2==null)
            {
                MessageBox.Show("Сначало создайте оба автомобиля");
                return;

            }
            if(car==null)
            {
                MessageBox.Show("Сначало создайте 1 автомобиль");
                return;
            }
            if(car2==null)
            {
                MessageBox.Show("Сначало создайте 2 автомобиль");
                return;
            }
            // Сравниваем
            if (car > car2)
            {
                MessageBox.Show("Первый автомобиль круче второго");
                
            }
            else if(car<car2)
            {
                MessageBox.Show("Второй автомобиль круче первого");
                
            }
            else
            {
                MessageBox.Show("Автомобили одинаковые");
            }
        }
    }
}
