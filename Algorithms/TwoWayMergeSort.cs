using System;
using System.Collections.Generic;
using System.Linq;

namespace ExternalSortVisualization.Algorithms
{
    public class TwoWayMergeSort : IExternalSortAlgorithm
    {
        public List<SortStep> Sort(List<int> data)
        {
            var steps = new List<SortStep>();

            if (data.Count == 0) return steps;

            // Создаем временные файлы
            var fileA = new List<int>();
            var fileB = new List<int>();
            var fileC = new List<int>();
            var fileD = new List<int>();

            AddStep(steps, "НАЧАЛО СОРТИРОВКИ",
                   fileA, fileB, fileC, fileD,
                   $"НАЧАЛО ПРОЦЕССА ДВУХПУТЕВОЙ СОРТИРОВКИ СЛИЯНИЕМ\r\n\r\n" +
                   $"Исходный массив: {string.Join(", ", data)}\r\n" +
                   $"Количество элементов: {data.Count}\r\n\r\n" +
                   $"Созданы 4 рабочих файла:\r\n" +
                   $" - Файл A и B: для хранения разделенных данных\r\n" +
                   $" - Файл C и D: для временного хранения результатов слияния\r\n\r\n" +
                   $"АЛГОРИТМ:\r\n" +
                   $"1. Фаза распределения: данные попеременно распределяются по файлам A и B\r\n" +
                   $"2. Фаза слияния: серии из A и B сливаются в C и D\r\n" +
                   $"3. Размер серий удваивается на каждой итерации\r\n" +
                   $"4. Процесс повторяется до полной сортировки");

            // Фаза распределения
            DistributePhase(data, fileA, fileB, steps, fileC, fileD);

            // Фаза слияния
            MergePhase(fileA, fileB, fileC, fileD, steps, data.Count);

            AddStep(steps, "СОРТИРОВКА ЗАВЕРШЕНА",
                   fileA, fileB, fileC, fileD,
                   $"ПРОЦЕСС СОРТИРОВКИ УСПЕШНО ЗАВЕРШЕН\r\n\r\n" +
                   $"Результирующий отсортированный массив: {string.Join(", ", fileA)}\r\n" +
                   $"Количество элементов: {fileA.Count}\r\n\r\n" +
                   $"Проверка сортировки: {(IsSorted(fileA) ? "УСПЕШНО - все элементы в порядке возрастания" : "ОШИБКА - массив не отсортирован")}\r\n\r\n" +
                   $"Общее количество шагов алгоритма: {steps.Count}");

            return steps;
        }

        private void DistributePhase(List<int> source, List<int> fileA, List<int> fileB,
                                   List<SortStep> steps, List<int> fileC, List<int> fileD)
        {
            AddStep(steps, "ФАЗА РАСПРЕДЕЛЕНИЯ - НАЧАЛО",
                   fileA, fileB, fileC, fileD,
                   $"ФАЗА РАСПРЕДЕЛЕНИЯ ДАННЫХ\r\n\r\n" +
                   $"Цель: равномерно распределить исходные данные по файлам A и B\r\n\r\n" +
                   $"Стратегия распределения:\r\n" +
                   $" - Элементы с четными индексами (0, 2, 4, ...) → файл A\r\n" +
                   $" - Элементы с нечетными индексами (1, 3, 5, ...) → файл B\r\n\r\n" +
                   $"Всего элементов для распределения: {source.Count}");

            for (int i = 0; i < source.Count; i++)
            {
                if (i % 2 == 0)
                {
                    fileA.Add(source[i]);
                    AddStep(steps, $"РАСПРЕДЕЛЕНИЕ ЭЛЕМЕНТА {i + 1}",
                           fileA, fileB, fileC, fileD,
                           $"РАСПРЕДЕЛЕНИЕ ЭЛЕМЕНТА {i + 1} ИЗ {source.Count}\r\n\r\n" +
                           $"Элемент: {source[i]}\r\n" +
                           $"Позиция в исходном массиве: {i} (четный индекс)\r\n" +
                           $"Назначение: файл A\r\n\r\n" +
                           $"Текущее состояние файлов:\r\n" +
                           $" - Файл A: {fileA.Count} элементов\r\n" +
                           $" - Файл B: {fileB.Count} элементов\r\n\r\n" +
                           $"Прогресс: {i + 1}/{source.Count} элементов распределено",
                           highlightFile: "Файл A", highlightIndex: fileA.Count - 1);
                }
                else
                {
                    fileB.Add(source[i]);
                    AddStep(steps, $"РАСПРЕДЕЛЕНИЕ ЭЛЕМЕНТА {i + 1}",
                           fileA, fileB, fileC, fileD,
                           $"РАСПРЕДЕЛЕНИЕ ЭЛЕМЕНТА {i + 1} ИЗ {source.Count}\r\n\r\n" +
                           $"Элемент: {source[i]}\r\n" +
                           $"Позиция в исходном массиве: {i} (нечетный индекс)\r\n" +
                           $"Назначение: файл B\r\n\r\n" +
                           $"Текущее состояние файлов:\r\n" +
                           $" - Файл A: {fileA.Count} элементов\r\n" +
                           $" - Файл B: {fileB.Count} элементов\r\n\r\n" +
                           $"Прогресс: {i + 1}/{source.Count} элементов распределено",
                           highlightFile: "Файл B", highlightIndex: fileB.Count - 1);
                }
            }

            AddStep(steps, "ФАЗА РАСПРЕДЕЛЕНИЯ - ЗАВЕРШЕНИЕ",
                   fileA, fileB, fileC, fileD,
                   $"ФАЗА РАСПРЕДЕЛЕНИЯ УСПЕШНО ЗАВЕРШЕНА\r\n\r\n" +
                   $"Итоговое распределение:\r\n" +
                   $" - Файл A: {fileA.Count} элементов\r\n" +
                   $" - Файл B: {fileB.Count} элементов\r\n\r\n" +
                   $"Сумма: {fileA.Count + fileB.Count} элементов (проверка)\r\n\r\n" +
                   $"Содержание файлов:\r\n" +
                   $" - Файл A: {string.Join(", ", fileA)}\r\n" +
                   $" - Файл B: {string.Join(", ", fileB)}\r\n\r\n" +
                   $"Следующий этап: начало фазы слияния с размером серий = 1");
        }

        private void MergePhase(List<int> fileA, List<int> fileB, List<int> fileC,
                              List<int> fileD, List<SortStep> steps, int totalElements)
        {
            int runSize = 1;
            int phase = 1;

            while (runSize < totalElements)
            {
                AddStep(steps, $"ФАЗА СЛИЯНИЯ {phase} - НАЧАЛО",
                       fileA, fileB, fileC, fileD,
                       $"ФАЗА СЛИЯНИЯ {phase}\r\n\r\n" +
                       $"Размер серий: {runSize}\r\n\r\n" +
                       $"Принцип работы:\r\n" +
                       $" - Серии из файлов A и B сливаются попарно\r\n" +
                       $" - Результат записывается в файлы C и D попеременно\r\n" +
                       $" - После слияния всех серий файлы меняются ролями\r\n\r\n" +
                       $"Текущее состояние:\r\n" +
                       $" - Файл A: {fileA.Count} элементов\r\n" +
                       $" - Файл B: {fileB.Count} элементов");

                // Очищаем выходные файлы
                fileC.Clear();
                fileD.Clear();

                // Выполняем слияние
                PerformMerge(fileA, fileB, fileC, fileD, runSize, steps, phase);

                // Подготавливаем файлы для следующей фазы
                PrepareForNextPhase(fileA, fileB, fileC, fileD, steps, phase);

                runSize *= 2;
                phase++;

                AddStep(steps, $"ФАЗА СЛИЯНИЯ {phase - 1} - ЗАВЕРШЕНИЕ",
                       fileA, fileB, fileC, fileD,
                       $"ФАЗА СЛИЯНИЯ {phase - 1} ЗАВЕРШЕНА\r\n\r\n" +
                       $"Новый размер серий: {runSize}\r\n\r\n" +
                       $"Результат фазы:\r\n" +
                       $" - Файл A: {fileA.Count} элементов\r\n" +
                       $" - Файл B: {fileB.Count} элементов\r\n\r\n" +
                       $"Проверка сортировки: {(IsSorted(fileA) && fileB.Count == 0 ? "УСПЕШНО" : "ПРОДОЛЖАЕМ")}");
            }
        }

        private void PerformMerge(List<int> input1, List<int> input2,
                                List<int> output1, List<int> output2,
                                int runSize, List<SortStep> steps, int phase)
        {
            int i = 0, j = 0;
            int outputFile = 0; // 0 - output1, 1 - output2
            int mergeCount = 0;

            while (i < input1.Count || j < input2.Count)
            {
                mergeCount++;
                int elementsInCurrentRun = 0;
                int remainingInRun1 = runSize;
                int remainingInRun2 = runSize;

                AddStep(steps, $"СЛИЯНИЕ {mergeCount} - НАЧАЛО",
                       input1, input2, output1, output2,
                       $"НАЧАЛО СЛИЯНИЯ {mergeCount}\r\n\r\n" +
                       $"Текущие позиции:\r\n" +
                       $" - Файл A: элемент {i} из {input1.Count}\r\n" +
                       $" - Файл B: элемент {j} из {input2.Count}\r\n\r\n" +
                       $"Выходной файл: {(outputFile == 0 ? "C" : "D")}\r\n\r\n" +
                       $"Размер серий для слияния: {runSize}",
                       highlightFile1: "Файл A", highlightIndex1: i,
                       highlightFile2: "Файл B", highlightIndex2: j);

                // Сливаем две серии
                while ((remainingInRun1 > 0 && i < input1.Count) ||
                       (remainingInRun2 > 0 && j < input2.Count))
                {
                    if (remainingInRun1 > 0 && i < input1.Count &&
                        (remainingInRun2 == 0 || j >= input2.Count || input1[i] <= input2[j]))
                    {
                        string comparisonResult = j >= input2.Count ? "Файл B пуст" :
                                                input1[i] <= input2[j] ? $"{input1[i]} ≤ {input2[j]}" : "ошибка логики";

                        var compInfo = new ComparisonInfo
                        {
                            File1Name = "Файл A",
                            File1Index = i,
                            File1Value = input1[i],
                            File2Name = "Файл B",
                            File2Index = j < input2.Count ? j : -1,
                            File2Value = j < input2.Count ? input2[j] : 0,
                            Result = $"Выбран элемент {input1[i]} из файла A"
                        };

                        AddStep(steps, $"ВЫБОР ИЗ ФАЙЛА A",
                               input1, input2, output1, output2,
                               $"СРАВНЕНИЕ ЭЛЕМЕНТОВ:\r\n\r\n" +
                               $" - Файл A[{i}]: {input1[i]}\r\n" +
                               $"{(j < input2.Count ? $" - Файл B[{j}]: {input2[j]}" : " - Файл B: закончился")}\r\n\r\n" +
                               $"Решение: выбран элемент {input1[i]} из файла A\r\n\r\n" +
                               $"Причина: {comparisonResult}\r\n\r\n" +
                               $"Прогресс слияния {mergeCount}:\r\n" +
                               $" - Слито элементов: {elementsInCurrentRun}\r\n" +
                               $" - Осталось в серии A: {remainingInRun1}\r\n" +
                               $" - Осталось в серии B: {remainingInRun2}",
                               highlightFile1: "Файл A", highlightIndex1: i,
                               highlightFile2: "Файл B", highlightIndex2: j,
                               comparisonInfo: compInfo);

                        AddToOutput(output1, output2, outputFile, input1[i]);
                        i++;
                        remainingInRun1--;
                        elementsInCurrentRun++;
                    }
                    else if (remainingInRun2 > 0 && j < input2.Count)
                    {
                        string comparisonResult = i >= input1.Count ? "Файл A пуст" :
                                                input2[j] < input1[i] ? $"{input2[j]} < {input1[i]}" : "ошибка логики";

                        var compInfo = new ComparisonInfo
                        {
                            File1Name = "Файл A",
                            File1Index = i < input1.Count ? i : -1,
                            File1Value = i < input1.Count ? input1[i] : 0,
                            File2Name = "Файл B",
                            File2Index = j,
                            File2Value = input2[j],
                            Result = $"Выбран элемент {input2[j]} из файла B"
                        };

                        AddStep(steps, $"ВЫБОР ИЗ ФАЙЛА B",
                               input1, input2, output1, output2,
                               $"СРАВНЕНИЕ ЭЛЕМЕНТОВ:\r\n\r\n" +
                               $"{(i < input1.Count ? $" - Файл A[{i}]: {input1[i]}" : " - Файл A: закончился")}\r\n" +
                               $" - Файл B[{j}]: {input2[j]}\r\n\r\n" +
                               $"Решение: выбран элемент {input2[j]} из файла B\r\n\r\n" +
                               $"Причина: {comparisonResult}\r\n\r\n" +
                               $"Прогресс слияния {mergeCount}:\r\n" +
                               $" - Слито элементов: {elementsInCurrentRun}\r\n" +
                               $" - Осталось в серии A: {remainingInRun1}\r\n" +
                               $" - Осталось в серии B: {remainingInRun2}",
                               highlightFile1: "Файл A", highlightIndex1: i,
                               highlightFile2: "Файл B", highlightIndex2: j,
                               comparisonInfo: compInfo);

                        AddToOutput(output1, output2, outputFile, input2[j]);
                        j++;
                        remainingInRun2--;
                        elementsInCurrentRun++;
                    }
                }

                // Переключаем выходной файл
                outputFile = 1 - outputFile;

                AddStep(steps, $"СЛИЯНИЕ {mergeCount} - ЗАВЕРШЕНИЕ",
                       input1, input2, output1, output2,
                       $"СЛИЯНИЕ {mergeCount} ЗАВЕРШЕНО\r\n\r\n" +
                       $"Итоги слияния {mergeCount}:\r\n" +
                       $" - Слито элементов: {elementsInCurrentRun}\r\n\r\n" +
                       $"Новый выходной файл: {(outputFile == 0 ? "C" : "D")}\r\n\r\n" +
                       $" - Осталось в файле A: {Math.Max(0, input1.Count - i)} элементов\r\n" +
                       $" - Осталось в файле B: {Math.Max(0, input2.Count - j)} элементов");
            }
        }

        private void PrepareForNextPhase(List<int> fileA, List<int> fileB,
                                       List<int> fileC, List<int> fileD,
                                       List<SortStep> steps, int phase)
        {
            // Сохраняем текущее состояние для отчета
            var oldA = new List<int>(fileA);
            var oldB = new List<int>(fileB);
            var oldC = new List<int>(fileC);
            var oldD = new List<int>(fileD);

            // Очищаем и перезаписываем файлы
            fileA.Clear();
            fileA.AddRange(fileC);

            fileB.Clear();
            fileB.AddRange(fileD);

            fileC.Clear();
            fileD.Clear();

            AddStep(steps, $"ПОДГОТОВКА К ФАЗЕ {phase + 1}",
                   fileA, fileB, fileC, fileD,
                   $"ПОДГОТОВКА К СЛЕДУЮЩЕЙ ФАЗЕ СЛИЯНИЯ\r\n\r\n" +
                   $"Смена ролей файлов:\r\n" +
                   $" - Старые выходные файлы становятся новыми входными\r\n" +
                   $" - Файлы C и D очищаются для следующего слияния\r\n\r\n" +
                   $"Изменения:\r\n" +
                   $" - Файл A: {oldA.Count} → {fileA.Count} элементов\r\n" +
                   $" - Файл B: {oldB.Count} → {fileB.Count} элементов\r\n" +
                   $" - Файл C: {oldC.Count} → 0 элементов\r\n" +
                   $" - Файл D: {oldD.Count} → 0 элементов\r\n\r\n" +
                   $"Готово к фазе слияния {phase + 1}");
        }

        private bool IsSorted(List<int> list)
        {
            for (int i = 1; i < list.Count; i++)
            {
                if (list[i] < list[i - 1])
                    return false;
            }
            return true;
        }

        private void AddToOutput(List<int> output1, List<int> output2, int outputFile, int value)
        {
            if (outputFile == 0)
                output1.Add(value);
            else
                output2.Add(value);
        }

        private void AddStep(List<SortStep> steps, string description,
                   List<int> fileA, List<int> fileB,
                   List<int> fileC, List<int> fileD, string detailedExplanation,
                   string highlightFile = null, int highlightIndex = -1,
                   string highlightFile1 = null, int highlightIndex1 = -1,
                   string highlightFile2 = null, int highlightIndex2 = -1,
                   ComparisonInfo comparisonInfo = null)
        {
            var step = new SortStep
            {
                StepNumber = steps.Count + 1,
                Description = description,
                DetailedExplanation = detailedExplanation,
                CurrentComparison = comparisonInfo
            };

            // Добавляем файлы с выделением, если указано
            step.Files.Add(CreateFileState("Файл A", fileA, fileA.Count > 0,
                highlightFile == "Файл A" ? highlightIndex :
                highlightFile1 == "Файл A" ? highlightIndex1 :
                highlightFile2 == "Файл A" ? highlightIndex2 : -1,
                highlightFile == "Файл A" || highlightFile1 == "Файл A" || highlightFile2 == "Файл A" ? "←" : null));

            step.Files.Add(CreateFileState("Файл B", fileB, fileB.Count > 0,
                highlightFile == "Файл B" ? highlightIndex :
                highlightFile1 == "Файл B" ? highlightIndex1 :
                highlightFile2 == "Файл B" ? highlightIndex2 : -1,
                highlightFile == "Файл B" || highlightFile1 == "Файл B" || highlightFile2 == "Файл B" ? "←" : null));

            step.Files.Add(CreateFileState("Файл C", fileC, fileC.Count > 0));
            step.Files.Add(CreateFileState("Файл D", fileD, fileD.Count > 0));

            steps.Add(step);
        }

        private FileState CreateFileState(string name, List<int> data, bool isActive,
                                int highlightedIndex = -1, string pointerLabel = null)
        {
            return new FileState
            {
                FileName = name,
                Data = new List<int>(data),
                IsActive = isActive,
                HighlightedIndex = highlightedIndex,
                ShowPointer = highlightedIndex >= 0 && !string.IsNullOrEmpty(pointerLabel),
                PointerLabel = pointerLabel
            };
        }

        public string GetDescription()
        {
            return @"ДВУХПУТЕВАЯ СОРТИРОВКА СЛИЯНИЕМ

ОСНОВНАЯ ИДЕЯ:
Алгоритм разделяет исходные данные на две части, сортирует их рекурсивно, 
затем объединяет две отсортированные части в один отсортированный массив.

ПРИНЦИП РАБОТЫ:
1. РАСПРЕДЕЛЕНИЕ - Исходные данные попеременно распределяются по двум файлам
2. СЛИЯНИЕ - Элементы из обоих файлов сравниваются и сливаются в упорядоченные последовательности
3. УВЕЛИЧЕНИЕ СЕРИЙ - На каждой следующей фазе размер упорядоченных серий удваивается
4. ПОВТОРЕНИЕ - Процесс повторяется до полной сортировки всех элементов

ОСОБЕННОСТИ:
- Временная сложность: O(n log n) в любом случае
- Пространственная сложность: O(n)
- Стабильная сортировка
- Эффективна для больших объемов данных

ПРЕИМУЩЕСТВА:
- Гарантированное время выполнения
- Устойчивость к исходному порядку данных
- Хорошая производительность на внешней памяти";
        }
    }
}