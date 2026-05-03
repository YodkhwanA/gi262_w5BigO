using UnityEngine;
using AssignmentSystem.Services;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;
using System.Reflection;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System;

namespace Assignment
{
    public class StudentSolution : IAssignment
    {
        #region Lecture
        public void LCT01_SelectionSortAscending(int[] numbers)
        {
            int n = numbers.Length;
            for (int i = 0; i < n; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++) //ถ้า j < n ก็จะหาช่องต่อไปเรื่อยๆ
                {
                    if (numbers[j] < numbers[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = numbers[minIndex];
                numbers[minIndex] = numbers[i];
                numbers[i] = temp;
            }
            foreach (int i in numbers)
            {
                Debug.Log(i);
            }
        }

        public void LCT02_BubbleSortAscending(int[] numbers)
        {
            int n = numbers.Length;
            for (int i = 0; i < n - 1; i++) //มีหน้าที่หาข้อมูลทั้งหมดของเรา
            {
                //มีหน้าที่ตรวจว่าค่าของเรามีค่าน้อยกว่าหรือยัง
                for (int j = 0; j < numbers.Length - i - 1; j++) //ทำหน้าที่ตัดหัว ย่อยข้อมูลของเราลงไปเรื่อยๆ
                {
                    if (numbers[j] > numbers[j + 1]) //เช็คว่าตัวเลขในช่องนี้กับช่องถัดไป ใครมีเลขมากกว่ากัน เข้าตัวอย่างตรงที่เป็นการเรียงลูกบอลจากน้อยไปมากเรื่อยๆ
                    {
                        int temp = numbers[j]; //ทำให้ช่องแรกว่าง
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;

                        //แต่ในปัจจุบันสามารถเขียนแค่นี้ได้เลย
                        //(numbers[j], numbers[j + 1]) = (numbers[j + 1], numbers[j]);
                    }
                }
            }
            foreach (var num in numbers)
            {
                Debug.Log(num);
            }
        }

        public void LCT03_InsertionSortAscending(int[] numbers)
        {
            int n = numbers.Length;
            for (int i = 1; i < n; i++) //เริ่มที่ช่องที่ 1 เพราะ 0 พร้อมเลื่อนค่าอยู่แล้ว จบที่ n เพราะไม่รู้ว่าช่องสุดท้ายอยู่ที่ช่องเท่าไหร่ห
            {
                int key = numbers[i];
                int j = i - 1;
                while (j >= 0 && numbers[j] > key) // j มีค่ามากกว่าหรือยัง
                {
                    numbers[j + 1] = numbers[j]; //เลื่อนค่าถัดไปหลังจากเช็คแล้ว
                    j--;
                }
                numbers[j + 1] = key;
            }
            foreach (var num in numbers)
            {
                Debug.Log(num);
            }
        }

        #endregion

        #region Assignment

        public void AS01_SelectionSortDescending(int[] numbers) //มาก > น้อย
        {
            int n = numbers.Length;
            for (int i = 0; i < n; i++)
            {
                int maxIndex = i;
                for (int j = i + 1; j < n; j++) //ถ้า j < n ก็จะหาช่องต่อไปเรื่อยๆ
                {
                    if (numbers[j] > numbers[maxIndex]) //แก้เครื่องหมายตรงนี้
                    {
                        maxIndex = j;
                    }
                }
                int temp = numbers[maxIndex];
                numbers[maxIndex] = numbers[i];
                numbers[i] = temp;
            }
            foreach (int i in numbers)
            {
                Debug.Log(i);
            }
        }

        public void AS02_BubbleSortDescending(int[] numbers) //มาก > น้อย
        {
            int n = numbers.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < numbers.Length - i - 1; j++)
                {
                    if (numbers[j] < numbers[j + 1]) //แก้เครื่องหมายตรงนี้
                    {
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }

            foreach (var num in numbers)
            {
                Debug.Log(num);
            }
        }

        public void AS03_InsertionSortDescending(int[] numbers) //มาก > น้อย
        {
            int n = numbers.Length;
            for (int i = 1; i < n; i++)
            {
                int key = numbers[i];
                int j = i - 1;
                while (j >= 0 && numbers[j] < key) //แก้เครื่องหมายตรงนี้
                {
                    numbers[j + 1] = numbers[j];
                    j--;
                }
                numbers[j + 1] = key;
            }
            foreach (var num in numbers)
            {
                Debug.Log(num);
            }
        }

        public void AS04_FindTheSecondLargestNumber(int[] numbers)
        {
            int[] num = numbers;
            int max1 = int.MinValue; //ค่ามากสุดอันดับ 1
            int max2 = int.MinValue; //ค่ามากสุดอันดับ 2
            foreach (var value in numbers)
            {
                if (value > max1) 
                {
                    max2 = max1; //เลื่อนค่า max1 เดิมไปเป็น max2
                    max1 = value; //อัพเดตค่า max1 ใหม่
                }
                else if (value > max2 && value != max1)
                {
                    max2 = value;
                }
            }
            Debug.Log(max2);
        }

        #endregion

        #region Extra

        public void EX01_FindLongestConsecutiveSequence(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0) //เช็คว่ามี / ไม่มี
            {
                return;
            }

            // 1. สร้าง HashSet เพื่อการค้นหาที่รวดเร็ว
            HashSet<int> numSet = new HashSet<int>(numbers);
            int maxLength = 0;

            foreach (var num in numbers)
            {
                // 3. ตรวจสอบว่าเป็นจุดเริ่มต้นหรือไม่
                if (!numSet.Contains(num - 1))
                {
                    int currentNum = num;
                    int currentLength = 1;

                    // 4. นับลำดับต่อเนื่อง
                    while (numSet.Contains(currentNum + 1))
                    {
                        currentNum++;
                        currentLength++;
                    }

                    // 5. อัปเดตค่าสูงสุด
                    maxLength = Math.Max(maxLength, currentLength);
                }
            }

            Debug.Log($"The longest consecutive sequence is: {maxLength}");
        }

        #endregion
    }
}