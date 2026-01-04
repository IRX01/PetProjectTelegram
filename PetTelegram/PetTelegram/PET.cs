using System;

namespace PetTelegram
{
    public class PET
    {
        // ====== Константы ======
        private const int MaxValue = 10;
        private const int MinValue = 1;

        // ====== Таймеры ======
        private DateTime lastEat = DateTime.Now;
        private DateTime lastInteraction = DateTime.Now;
        private DateTime lastSleepTick = DateTime.Now;

        // ====== Характеристики ======
        private string name = "";
        private string type = "";
        

        private int hunger = 5;
        private int happines = 5;
        private int energy = 5;

        private bool isSleep;
        private bool canEat;
        private bool awaiking;

        // ====== Инициализация ======
        public void Сharacteristics(string type, string name)
        {
            this.type = type;
            this.name = name;
        }

        // ====== Основное обновление ======
        public void PetUpdate()
        {
            if (isSleep)
                return;

            if ((DateTime.Now - lastEat).TotalSeconds >= 5)
            {
                hunger++;
                lastEat = DateTime.Now;
            }
            if((DateTime.Now - lastSleepTick).TotalSeconds >= 15)
            {
                energy--;
                lastSleepTick = DateTime.Now;
            }

            if ((DateTime.Now - lastInteraction).TotalSeconds >= 10)
            {
                happines--;
                lastInteraction = DateTime.Now;
            }

            UpdateCanEat();
        }

        // ====== Сон (работает отдельно) ======
        public void Sleep()
        {
            awaiking = false;
            if(issleep)
            {
                if ((DateTime.Now - lastSleepTick).TotalSeconds >= 2)
                {
                    hunger++;
                    energy += 2;
                    lastSleepTick = DateTime.Now;
                }

                if (energy >= MaxValue)
                {
                    energy = MaxValue;
                    isSleep = false;
                    awaiking = true;
                }
                MinMaxValues();
            }
        }

        // ====== Ограничения ======
        public void MinMaxValues()
        {
            hunger = Clamp(hunger);
            happines = Clamp(happines);
            energy = Clamp(energy);
        }

        private int Clamp(int value)
        {
            if (value < MinValue) return MinValue;
            if (value > MaxValue) return MaxValue;
            return value;
        }

        // ====== Действия ======
        public void Eat()
        {
            UpdateCanEat();
            if (isSleep || !canEat)
                return;

            hunger = MinValue;
            lastEat = DateTime.Now;
            lastInteraction = DateTime.Now;
            MinMaxValues();  
        }

        public void Massage()
        {
            if(!isSleep)
            {
            happines++;
            lastInteraction = DateTime.Now;
            MinMaxValues();
            }
            
        }

        public void Play()
        {
            if (!isSleep)
            {
            happines += 2;
            hunger++;
            energy--;
            lastInteraction = DateTime.Now;
            MinMaxValues();
            }
            
        }

        public void GoToSleep()
        {
            if (isSleep)
            return;
                isSleep = true;
                lastSleepTick = DateTime.Now;
            
        }

        // ====== Логика ======
        private void UpdateCanEat()
        {
            if(hunger >= 6)
            canEat = true;
            if(hunger == 1)
            canEat = false;
        }

        // ====== Геттеры (только чтение) ======
        public int hungerValue => hunger;
        public int energyValue => energy;
        public int happinesValue => happines;
        public string nameValue => name;

        public bool issleep => isSleep;
        public bool caneat => canEat;
        public bool Awaiking => awaiking;
        
    }
}

