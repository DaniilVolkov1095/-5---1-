using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ПР_5____1_версия
{
    //internal class Class1
    //{
    //}
    // Класс машина, который содержит основные характеристики: бренд, кол/во цилиндров и мощность
    public class MYCar
    {
        // Автоматическое свойство для хранения марки автомобиля:позволяет читать и устанавливать значение
        public string Brand { get; set; }
        // Поле для хранения кол/ва цилиндров
        private int cylinders;
        // Свойство Cylinders
        public int Cylinders
        {
            get { return cylinders; } // Возращаем значение поля
            set
            {
                if (value > 0)
                {
                    cylinders = value; // Если значение больше нуля, устанавливаем
                }
                else // При неккоректном значении выводим исключение
                {
                    throw new ArgumentException("Значение кол/во цилиндров должно быть больше нуля!!!");
                }
            }
        }
        // Поле для хранения мощности машины
        private int power;
        // Свойство
        public int Power
        {
            get { return power; } // Возращаем значение поля
            set
            {
                if (value > 0)
                {
                    power = value; //Если значение больше нуля, устанавливаем
                }
                else // При неккоректном значении выводим исключение
                {
                    throw new ArgumentException("Значение мощность должно быть больше нуля");
                }
            }
        }

        // Конструктор c параметрами - создаем объект с заданными параметрами
        public MYCar(string brandn, int cylindersn, int powern)
        {
            Brand = brandn;
            Cylinders = cylindersn;
            Power = powern;
        }

        // Конструктор по умолчанию - создаем  объект с предустановленными значениями
        public MYCar()
        {
            Brand = "Lada";
            Cylinders = 4;
            Power = 90;
        }

        // Перегруженные методы - методы с одинаковым именем, но с разными параметрами
        // Установка только марки автомобиля
        public void SetParams(string brandn)
        {
            Brand = brandn; // Обновляем только марку
        }
        // Установка марки и количества цилиндров
        public void SetParams(string brandn, int cylindersn)
        {
            Brand = brandn; // Обновляем марку и кол/во цилиндров
            Cylinders = cylindersn;
        }

        //  Установка всех параметров автомобиля
        public void SetParams(string brandn, int cylindersn, int powern)
        {
            // Обновляем все параметры
            Brand = brandn;
            Cylinders = cylindersn;
            Power = powern;
        }
        // Устанавливаем только кол/во цилиндров и мощность автомобиля
        public void SetParams(int cylindersn, int powern)
        {
            Cylinders = cylindersn;
            Power = powern;
        }

        // Метод для вывода информации об автомобиле
        public string Show()
        {
            // Формируем строку с описанием автомобиля
            string info = "Марка машины " + Brand + " у которой " + Cylinders + " цилиндров и мощность " + Power + " л.с";
            return info; // Возрощаем готовую строку
        }
        // Методы к  5 практической
        // Метод для увелечения мощности автомобиля на 1
        public static MYCar operator ++(MYCar car)
        {
            car.Power = car.Power + 1;
            return car;
        }
        // Операции сравнения крутости машины
        // Машина считается круче, если у одной количество цилиндров и мощность больше
        // Или при равенстве одного из параметров второй больше
        public static bool operator >(MYCar car1, MYCar car2)
        {
            // Если параметры первой машины больше, чем во второй
            if (car1.Cylinders > car2.Cylinders && car1.Power > car2.Power) return true;
            // Если количество цилиндров двух машин одинаковы, но мощности разные
            if (car1.Cylinders == car2.Cylinders && car1.Power > car2.Power) return true;
            // Если количество цилиндров у первой машины больше, чем у второй, а мощности одинаковые
            if (car1.Cylinders > car2.Cylinders && car1.Power == car2.Power) return true;
            else return false;

        }
        // Вторая машина мощнее первой
        public static bool operator <(MYCar car1, MYCar car2)
        {
            // Если параметры второй машины больше, чем у первой
            if (car1.Cylinders < car2.Cylinders && car1.Power < car2.Power) return true;
            // Если количество цилиндров одинаково, но мощность у второй больше
            if (car1.Cylinders == car2.Cylinders && car1.Power < car2.Power) return true;
            // Если мощность одинакова, но цилиндров у второй больше
            if (car1.Cylinders < car2.Cylinders && car1.Power == car2.Power) return true;
            return false;
        }
    }
}
