using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

namespace HashingDemo
{
    public partial class Form1 : Form
    {
        private string[] hashTable;
        private int[] rand8;
        private Random random = new Random();
        private int lastUsedHashMethod = -1;
        private int tableSize = 256;
        private int occupiedSlots = 0;
        private bool[] causedCollision; 

        public Form1()
        {
            InitializeComponent();

            comboBoxHashFunction.Items.AddRange(new string[]
            {
                "Метод деления",
                "Метод середины квадрата",
                "Аддитивный метод (строка)",
                "Исключающее ИЛИ (строка)"
            });
            comboBoxHashFunction.SelectedIndex = 0;

            hashTable = new string[tableSize];
            causedCollision = new bool[tableSize];
            rand8 = new int[tableSize];
            InitRand8();
            InitializeTable();
        }

        private void InitRand8()
        {
            for (int i = 0; i < tableSize; i++)
            {
                rand8[i] = random.Next(0, 255);
            }
        }

        private void InitializeTable()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Add("index", "Индекс");
            dataGridView1.Columns.Add("value", "Значение");

            for (int i = 0; i < tableSize; i++)
            {
                hashTable[i] = null;
                causedCollision[i] = false;
                dataGridView1.Rows.Add(i, "");
            }
            occupiedSlots = 0;
        }

        private void ClearTable()
        {
            for (int i = 0; i < tableSize; i++)
            {
                hashTable[i] = null;
                causedCollision[i] = false;
            }
            occupiedSlots = 0;
            UpdateTable();
        }

        private bool CheckForDuplicate(string input, int initialHash)
        {
            int index = initialHash;
            for (int i = 0; i < tableSize; i++)
            {
                if (hashTable[index] == null)
                {
                    return false;
                }
                if (hashTable[index] == input)
                {
                    return true;
                }
                index = (index + 1) % tableSize;
            }
            return false;
        }

        private int FindSlot(string input, int initialHash)
        {
            int index = initialHash;
            for (int i = 0; i < tableSize; i++)
            {
                if (hashTable[index] == null)
                {
                    return index;
                }
                if (hashTable[index] == input)
                {
                    return -1;
                }
                causedCollision[index] = true; 
                index = (index + 1) % tableSize;
            }
            return -1;
        }

        private int GetHash(string input)
        {
            switch (comboBoxHashFunction.SelectedIndex)
            {
                case 0: 
                    if (int.TryParse(input, out int intKey))
                        return intKey % tableSize;
                    break;

                case 1: 
                    if (int.TryParse(input, out intKey))
                    {
                        long squared = (long)intKey * intKey;
                        long shifted = squared >> 11;
                        return (int)(shifted % 1024) % tableSize;
                    }
                    break;

                case 2: 
                    long sum = 0;
                    foreach (char c in input)
                        sum += c;
                    return (int)(sum % tableSize);

                case 3: 
                    long xorSum = 0;
                    for (int i = 0; i < input.Length; i++)
                        xorSum += input[i] ^ rand8[i % tableSize];
                    return (int)(xorSum % tableSize);
            }

            return 0;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string input = textBoxValue.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Введите значение", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (lastUsedHashMethod != comboBoxHashFunction.SelectedIndex)
            {
                ClearTable();
                lastUsedHashMethod = comboBoxHashFunction.SelectedIndex;
            }

            int hash = GetHash(input);

            if (CheckForDuplicate(input, hash))
            {
                MessageBox.Show("Это значение уже добавлено для данного метода. Дубликаты не допускаются.",
                    "Ошибка коллизии", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int slot = FindSlot(input, hash);
            if (slot == -1)
            {
                MessageBox.Show("Таблица заполнена, невозможно добавить новое значение.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            hashTable[slot] = input;
            occupiedSlots++;
            UpdateTable();
        }

        private void buttonSetSize_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxTableSize.Text, out int newSize) || newSize <= 0 || newSize > 10000)
            {
                MessageBox.Show("Введите корректный размер таблицы (целое число от 1 до 10000).",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tableSize = newSize;
            hashTable = new string[tableSize];
            causedCollision = new bool[tableSize];
            rand8 = new int[tableSize];
            InitRand8();
            InitializeTable();
            lastUsedHashMethod = -1;
        }

        private void UpdateTable()
        {
            for (int i = 0; i < tableSize; i++)
            {
                dataGridView1.Rows[i].Cells[1].Value = hashTable[i] ?? "";

                
                if (hashTable[i] != null && causedCollision[i])
                {
                    dataGridView1.Rows[i].Cells[1].Style.BackColor = Color.Yellow;
                }
                else
                {
                    dataGridView1.Rows[i].Cells[1].Style.BackColor = Color.White;
                }
            }
        }

        private void comboBoxCollision_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}