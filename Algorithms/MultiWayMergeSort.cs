using System;
using System.Collections.Generic;
using System.Linq;

namespace ExternalSortVisualization.Algorithms
{
    public class MultiWayMergeSort : IExternalSortAlgorithm
    {
        private const int NumberOfWays = 3; // 3-путевое слияние

        public List<SortStep> Sort(List<int> data)
        {
            var steps = new List<SortStep>();

            if (data.Count == 0) return steps;

            // Создаем файлы для многопутевого слияния
            var files = new List<List<int>>();
            for (int i = 0; i < NumberOfWays + 1; i++)
            {
                files.Add(new List<int>());
            }

            AddStep(steps, "НАЧАЛО СОРТИРОВКИ",
                   files,
                   $"НАЧАЛО ПРОЦЕССА {NumberOfWays}-ПУТЕВОЙ СОРТИРОВКИ СЛИЯНИЕМ\r\n\r\n" +
                   $"Исходный массив: {string.Join(", ", data)}\r\n" +
                   $"Количество элементов: {data.Count}\r\n\r\n" +
                   $"Созданы рабочие файлы:\r\n" +
                   $" - Файлы 1-{NumberOfWays}: для хранения разделенных данных\r\n" +
                   $" - Выходной файл: для временного хранения результатов слияния\r\n\r\n" +
                   $"АЛГОРИТМ:\r\n" +
                   $"1. Распределение данных по {NumberOfWays} файлам\r\n" +
                   $"2. {NumberOfWays}-путевое слияние серий из всех файлов\r\n" +
                   $"3. Размер серий увеличивается в {NumberOfWays} раз на каждой фазе\r\n" +
                   $"4. Процесс повторяется до полной сортировки");

            // Фаза распределения
            DistributePhase(data, files, steps);

            // Фаза слияния
            MergePhase(files, steps, data.Count);

            // Проверяем, что все элементы сохранились
            if (files[0].Count != data.Count)
            {
                AddStep(steps, "ОШИБКА: ПОТЕРЯ ЭЛЕМЕНТОВ",
                       files,
                       $"ОШИБКА АЛГОРИТМА: ПОТЕРЯ ЭЛЕМЕНТОВ\r\n\r\n" +
                       $"Исходное количество: {data.Count}\r\n" +
                       $"Финальное количество: {files[0].Count}\r\n" +
                       $"Потеряно элементов: {data.Count - files[0].Count}\r\n\r\n" +
                       $"Сортировка некорректна!");
            }
            else
            {
                AddStep(steps, "СОРТИРОВКА ЗАВЕРШЕНА",
                       files,
                       $"ПРОЦЕСС СОРТИРОВКИ УСПЕШНО ЗАВЕРШЕН\r\n\r\n" +
                       $"Результирующий отсортированный массив: {string.Join(", ", files[0])}\r\n" +
                       $"Количество элементов: {files[0].Count} (совпадает с исходным)\r\n\r\n" +
                       $"Проверка сортировки: {(IsSorted(files[0]) ? "УСПЕШНО - все элементы в порядке возрастания" : "ОШИБКА - массив не отсортирован")}\r\n\r\n" +
                       $"Общее количество шагов алгоритма: {steps.Count}");
            }

            return steps;
        }

        private void DistributePhase(List<int> source, List<List<int>> files, List<SortStep> steps)
        {
            AddStep(steps, "ФАЗА РАСПРЕДЕЛЕНИЯ - НАЧАЛО",
                   files,
                   $"ФАЗА РАСПРЕДЕЛЕНИЯ ДАННЫХ\r\n\r\n" +
                   $"Цель: равномерно распределить исходные данные по {NumberOfWays} файлам\r\n\r\n" +
                   $"Стратегия распределения: циклическое распределение\r\n" +
                   $"Элементы распределяются по файлам 1, 2, 3, 1, 2, 3, ...\r\n\r\n" +
                   $"Всего элементов для распределения: {source.Count}");

            for (int i = 0; i < source.Count; i++)
            {
                int fileIndex = i % NumberOfWays;
                files[fileIndex].Add(source[i]);

                // Создаем шаг с выделением добавленного элемента
                AddStep(steps, $"РАСПРЕДЕЛЕНИЕ ЭЛЕМЕНТА {i + 1}",
                       files,
                       $"РАСПРЕДЕЛЕНИЕ ЭЛЕМЕНТА {i + 1} ИЗ {source.Count}\r\n\r\n" +
                       $"Элемент: {source[i]}\r\n" +
                       $"Позиция в исходном массиве: {i}\r\n" +
                       $"Назначение: файл {fileIndex + 1}\r\n" +
                       $"Алгоритм: {i} mod {NumberOfWays} = {fileIndex}\r\n\r\n" +
                       $"Текущее состояние файлов:\r\n" +
                       $" - Файл 1: {files[0].Count} элементов\r\n" +
                       $" - Файл 2: {files[1].Count} элементов\r\n" +
                       $" - Файл 3: {files[2].Count} элементов\r\n\r\n" +
                       $"Прогресс: {i + 1}/{source.Count} элементов распределено",
                       highlightedFiles: new Dictionary<int, int> { { fileIndex, files[fileIndex].Count - 1 } });
            }

            // Проверяем распределение
            int totalDistributed = files[0].Count + files[1].Count + files[2].Count;

            AddStep(steps, "ФАЗА РАСПРЕДЕЛЕНИЯ - ЗАВЕРШЕНИЕ",
                   files,
                   $"ФАЗА РАСПРЕДЕЛЕНИЯ УСПЕШНО ЗАВЕРШЕНА\r\n\r\n" +
                   $"Итоговое распределение:\r\n" +
                   $" - Файл 1: {files[0].Count} элементов: {string.Join(", ", files[0])}\r\n" +
                   $" - Файл 2: {files[1].Count} элементов: {string.Join(", ", files[1])}\r\n" +
                   $" - Файл 3: {files[2].Count} элементов: {string.Join(", ", files[2])}\r\n\r\n" +
                   $"Сумма распределенных: {totalDistributed} элементов (ожидалось: {source.Count})\r\n" +
                   $"{(totalDistributed == source.Count ? "✓ Все элементы распределены правильно" : "✗ ОШИБКА: потеря элементов!")}\r\n\r\n" +
                   $"Следующий этап: начало {NumberOfWays}-путевого слияния с размером серий = 1");
        }

        private void MergePhase(List<List<int>> files, List<SortStep> steps, int totalElements)
        {
            int runSize = 1;
            int phase = 1;

            // Входные файлы (первые NumberOfWays файлов)
            var inputFiles = files.Take(NumberOfWays).ToList();
            // Выходной файл (последний файл)
            var outputFile = files[NumberOfWays];

            while (true)
            {
                // Проверяем общее количество элементов перед началом фазы
                int totalBeforePhase = inputFiles.Sum(f => f.Count);

                AddStep(steps, $"ФАЗА СЛИЯНИЯ {phase} - НАЧАЛО",
                       CreateFilesState(inputFiles, outputFile),
                       $"ФАЗА СЛИЯНИЯ {phase}: {NumberOfWays}-ПУТЕВОЕ СЛИЯНИЕ\r\n\r\n" +
                       $"Размер серий: {runSize}\r\n\r\n" +
                       $"Принцип работы:\r\n" +
                       $" - Одновременно сливаются серии из всех {NumberOfWays} файлов\r\n" +
                       $" - На каждом шаге выбирается минимальный элемент среди всех файлов\r\n" +
                       $" - Результат записывается в выходной файл\r\n\r\n" +
                       $"Текущее состояние (перед фазой):\r\n" +
                       $" - Файл 1: {inputFiles[0].Count} элементов\r\n" +
                       $" - Файл 2: {inputFiles[1].Count} элементов\r\n" +
                       $" - Файл 3: {inputFiles[2].Count} элементов\r\n" +
                       $" - Выходной файл: {outputFile.Count} элементов\r\n" +
                       $" - Всего элементов: {totalBeforePhase} (должно быть {totalElements})");

                // Очищаем выходной файл для новой фазы
                int outputFileSizeBefore = outputFile.Count;
                outputFile.Clear();

                // Выполняем многопутевое слияние
                PerformMultiWayMerge(inputFiles, outputFile, runSize, steps, phase, totalBeforePhase);

                // Проверяем количество элементов после слияния
                int totalAfterMerge = outputFile.Count;

                AddStep(steps, $"ФАЗА СЛИЯНИЯ {phase} - РЕЗУЛЬТАТ",
                       CreateFilesState(inputFiles, outputFile),
                       $"ФАЗА СЛИЯНИЯ {phase} ЗАВЕРШЕНА\r\n\r\n" +
                       $"Результат слияния:\r\n" +
                       $" - Выходной файл: {outputFile.Count} элементов\r\n" +
                       $" - Статус сохранности: {totalAfterMerge}/{totalBeforePhase} элементов\r\n" +
                       $"{(totalAfterMerge == totalBeforePhase ? "✓ Все элементы сохранены" : $"✗ ОШИБКА: потеряно {totalBeforePhase - totalAfterMerge} элементов")}\r\n\r\n" +
                       $"Статус сортировки: {(IsSorted(outputFile) ? "ОТСОРТИРОВАНО" : "НЕОТСОРТИРОВАНО")}\r\n\r\n" +
                       $"Размер серий для следующей фазы: {runSize * NumberOfWays}");

                if (IsSorted(outputFile))
                {
                    // Если отсортировано, копируем результат в первый файл
                    files[0].Clear();
                    files[0].AddRange(outputFile);
                    break;
                }

                // Подготавливаем файлы для следующей фазы
                PrepareForNextPhase(inputFiles, outputFile, files, runSize, steps, phase);

                runSize *= NumberOfWays;
                phase++;
            }
        }

        private void PerformMultiWayMerge(List<List<int>> inputFiles, List<int> outputFile,
                                        int runSize, List<SortStep> steps, int phase, int totalElements)
        {
            var pointers = new int[NumberOfWays];
            int totalMerged = 0;
            int mergeCount = 0;

            AddStep(steps, $"ФАЗА {phase}: НАЧАЛО МНОГОПУТЕВОГО СЛИЯНИЯ",
                   CreateFilesState(inputFiles, outputFile),
                   $"НАЧАЛО МНОГОПУТЕВОГО СЛИЯНИЯ\r\n\r\n" +
                   $"Всего элементов для слияния: {totalElements}\r\n" +
                   $"Размер серий: {runSize}\r\n\r\n" +
                   $"Начальные позиции указателей:\r\n" +
                   $" - Файл 1: 0/{inputFiles[0].Count}\r\n" +
                   $" - Файл 2: 0/{inputFiles[1].Count}\r\n" +
                   $" - Файл 3: 0/{inputFiles[2].Count}",
                   pointers: pointers);

            while (totalMerged < totalElements)
            {
                mergeCount++;

                AddStep(steps, $"ФАЗА {phase}: СЛИЯНИЕ {mergeCount} - НАЧАЛО",
                       CreateFilesState(inputFiles, outputFile),
                       $"НАЧАЛО СЛИЯНИЯ {mergeCount}\r\n\r\n" +
                       $"Текущие позиции указателей:\r\n" +
                       $" - Файл 1: {pointers[0]}/{inputFiles[0].Count}\r\n" +
                       $" - Файл 2: {pointers[1]}/{inputFiles[1].Count}\r\n" +
                       $" - Файл 3: {pointers[2]}/{inputFiles[2].Count}\r\n\r\n" +
                       $"Размер серии для слияния: {runSize}\r\n\r\n" +
                       $"Уже слито: {totalMerged}/{totalElements} элементов",
                       pointers: pointers);

                // Сливаем по одной серии из каждого файла
                int elementsInCurrentMerge = 0;
                var elementsTakenFromFiles = new int[NumberOfWays];

                while (elementsInCurrentMerge < runSize * NumberOfWays && totalMerged < totalElements)
                {
                    int? minValue = null;
                    int minFileIndex = -1;
                    var candidates = new List<(int value, int fileIndex)>();

                    // Находим минимальный элемент среди всех файлов в текущих сериях
                    for (int i = 0; i < NumberOfWays; i++)
                    {
                        if (pointers[i] < inputFiles[i].Count &&
                            elementsTakenFromFiles[i] < runSize)
                        {
                            int currentValue = inputFiles[i][pointers[i]];
                            candidates.Add((currentValue, i));
                            if (!minValue.HasValue || currentValue < minValue.Value)
                            {
                                minValue = currentValue;
                                minFileIndex = i;
                            }
                        }
                    }

                    if (!minValue.HasValue)
                    {
                        // Больше нет элементов для слияния в текущих сериях
                        break;
                    }

                    // Создаем шаг с сравнением кандидатов
                    string comparisonText = "Рассмотренные элементы:\r\n";
                    foreach (var candidate in candidates)
                    {
                        comparisonText += $" - Файл {candidate.fileIndex + 1}[{pointers[candidate.fileIndex]}]: {candidate.value}\r\n";
                    }
                    comparisonText += $"\r\nРешение: выбран элемент {minValue.Value} из файла {minFileIndex + 1}";

                    var compInfo = new ComparisonInfo
                    {
                        File1Name = $"Файл {minFileIndex + 1}",
                        File1Index = pointers[minFileIndex],
                        File1Value = minValue.Value,
                        File2Name = "другие файлы",
                        File2Index = -1,
                        File2Value = 0,
                        Result = $"Минимальный элемент: {minValue.Value} из файла {minFileIndex + 1}"
                    };

                    AddStep(steps, $"ФАЗА {phase}: ВЫБОР ЭЛЕМЕНТА",
                           CreateFilesState(inputFiles, outputFile),
                           $"ВЫБОР ЭЛЕМЕНТА {totalMerged + 1} ИЗ {totalElements}\r\n\r\n" +
                           comparisonText + $"\r\n\r\n" +
                           $"Текущий прогресс слияния {mergeCount}:\r\n" +
                           $" - Слито в текущем слиянии: {elementsInCurrentMerge}\r\n" +
                           $" - Всего слито: {totalMerged}\r\n" +
                           $" - Выходной файл: {outputFile.Count} элементов",
                           pointers: pointers,
                           highlightedFile: minFileIndex,
                           comparisonInfo: compInfo);

                    // Добавляем минимальный элемент в выходной файл
                    outputFile.Add(minValue.Value);
                    pointers[minFileIndex]++;
                    elementsTakenFromFiles[minFileIndex]++;
                    elementsInCurrentMerge++;
                    totalMerged++;
                }

                AddStep(steps, $"ФАЗА {phase}: СЛИЯНИЕ {mergeCount} - ЗАВЕРШЕНИЕ",
                       CreateFilesState(inputFiles, outputFile),
                       $"СЛИЯНИЕ {mergeCount} ЗАВЕРШЕНО\r\n\r\n" +
                       $"Итоги слияния {mergeCount}:\r\n" +
                       $" - Слито элементов: {elementsInCurrentMerge}\r\n" +
                       $" - Всего слито в фазе: {totalMerged}/{totalElements}\r\n\r\n" +
                       $"Текущие позиции:\r\n" +
                       $"   * Файл 1: {pointers[0]}/{inputFiles[0].Count}\r\n" +
                       $"   * Файл 2: {pointers[1]}/{inputFiles[1].Count}\r\n" +
                       $"   * Файл 3: {pointers[2]}/{inputFiles[2].Count}",
                       pointers: pointers);
            }

            AddStep(steps, $"ФАЗА {phase}: ВСЕ СЛИЯНИЯ ЗАВЕРШЕНЫ",
                   CreateFilesState(inputFiles, outputFile),
                   $"ВСЕ СЛИЯНИЯ ФАЗЫ {phase} ЗАВЕРШЕНЫ\r\n\r\n" +
                   $"Итоги фазы {phase}:\r\n" +
                   $" - Количество слияний: {mergeCount}\r\n" +
                   $" - Всего слито элементов: {totalMerged}/{totalElements}\r\n" +
                   $" - Выходной файл: {outputFile.Count} элементов\r\n\r\n" +
                   $"{(totalMerged == totalElements ? "✓ Все элементы успешно слиты" : $"✗ ОШИБКА: не все элементы слиты ({totalElements - totalMerged} потеряно)")}\r\n\r\n" +
                   $"Финальные позиции:\r\n" +
                   $"   * Файл 1: {pointers[0]}/{inputFiles[0].Count}\r\n" +
                   $"   * Файл 2: {pointers[1]}/{inputFiles[1].Count}\r\n" +
                   $"   * Файл 3: {pointers[2]}/{inputFiles[2].Count}",
                   pointers: pointers);
        }

        private void PrepareForNextPhase(List<List<int>> inputFiles, List<int> outputFile,
                                       List<List<int>> allFiles, int currentRunSize,
                                       List<SortStep> steps, int phase)
        {
            // Сохраняем текущее состояние для отчета
            var oldCounts = inputFiles.Select(f => f.Count).ToList();
            var oldOutput = outputFile.Count;

            // Проверяем количество элементов перед распределением
            int totalBeforeDistribution = outputFile.Count;

            // Очищаем входные файлы
            foreach (var file in inputFiles)
            {
                file.Clear();
            }

            // Распределяем отсортированные данные обратно по входным файлам
            for (int i = 0; i < outputFile.Count; i++)
            {
                int fileIndex = i % NumberOfWays;
                inputFiles[fileIndex].Add(outputFile[i]);
            }

            // Проверяем количество элементов после распределения
            int totalAfterDistribution = inputFiles.Sum(f => f.Count);

            // Создаем шаг с выделением распределяемых элементов
            AddStep(steps, $"ПОДГОТОВКА К ФАЗЕ {phase + 1}",
                   allFiles,
                   $"ПОДГОТОВКА К СЛЕДУЮЩЕЙ ФАЗЕ СЛИЯНИЯ\r\n\r\n" +
                   $"Распределение данных из выходного файла обратно по входным файлам:\r\n" +
                   $" - Алгоритм: циклическое распределение (индекс mod {NumberOfWays})\r\n" +
                   $" - Исходный размер выходного файла: {oldOutput} элементов\r\n\r\n" +
                   $"Новое распределение:\r\n" +
                   $"   * Файл 1: {inputFiles[0].Count} элементов (было {oldCounts[0]})\r\n" +
                   $"   * Файл 2: {inputFiles[1].Count} элементов (было {oldCounts[1]})\r\n" +
                   $"   * Файл 3: {inputFiles[2].Count} элементов (было {oldCounts[2]})\r\n\r\n" +
                   $"Проверка сохранности: {totalAfterDistribution}/{totalBeforeDistribution} элементов\r\n" +
                   $"{(totalAfterDistribution == totalBeforeDistribution ? "✓ Все элементы сохранены" : $"✗ ОШИБКА: потеряно {totalBeforeDistribution - totalAfterDistribution} элементов")}\r\n\r\n" +
                   $"Готово к фазе слияния {phase + 1} с размером серий {currentRunSize * NumberOfWays}");

            // Очищаем выходной файл для следующей фазы
            outputFile.Clear();
        }

        private List<List<int>> CreateFilesState(List<List<int>> inputFiles, List<int> outputFile)
        {
            var result = new List<List<int>>();
            result.AddRange(inputFiles);
            result.Add(outputFile);
            return result;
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

        private void AddStep(List<SortStep> steps, string description,
                           List<List<int>> files, string detailedExplanation,
                           Dictionary<int, int> highlightedFiles = null,
                           int[] pointers = null,
                           int highlightedFile = -1,
                           ComparisonInfo comparisonInfo = null)
        {
            var step = new SortStep
            {
                StepNumber = steps.Count + 1,
                Description = description,
                DetailedExplanation = detailedExplanation,
                CurrentComparison = comparisonInfo
            };

            for (int i = 0; i < files.Count - 1; i++)
            {
                var fileState = new FileState
                {
                    FileName = $"Файл {i + 1}",
                    Data = new List<int>(files[i]),
                    IsActive = files[i].Count > 0
                };

                // Устанавливаем выделение, если указано
                if (highlightedFiles != null && highlightedFiles.ContainsKey(i))
                {
                    fileState.HighlightedIndex = highlightedFiles[i];
                    fileState.ShowPointer = true;
                    fileState.PointerLabel = "←";
                }
                else if (pointers != null && i < pointers.Length && pointers[i] < files[i].Count)
                {
                    fileState.HighlightedIndex = pointers[i];
                    fileState.ShowPointer = true;
                    fileState.PointerLabel = highlightedFile == i ? "✓" : "→";
                }

                step.Files.Add(fileState);
            }

            // Последний файл - выходной
            step.Files.Add(new FileState
            {
                FileName = "Выходной файл",
                Data = new List<int>(files[files.Count - 1]),
                IsActive = files[files.Count - 1].Count > 0
            });

            steps.Add(step);
        }

        public string GetDescription()
        {
            return @"МНОГОПУТЕВАЯ СОРТИРОВКА СЛИЯНИЕМ

ОСНОВНАЯ ИДЕЯ:
Алгоритм использует более двух вспомогательных файлов для уменьшения 
количества проходов по данным и ускорения процесса сортировки.

ПРИНЦИП РАБОТЫ:
1. РАСПРЕДЕЛЕНИЕ - Данные равномерно распределяются по N вспомогательным файлам
2. N-ПУТЕВОЕ СЛИЯНИЕ - Одновременно сливаются серии из всех N файлов
3. ВЫБОР МИНИМАЛЬНОГО - На каждом шаге выбирается минимальный элемент среди всех файлов
4. УВЕЛИЧЕНИЕ СЕРИЙ - Размер серий увеличивается в N раз на каждой фазе
5. ПОВТОРЕНИЕ - Процесс продолжается до полной сортировки

ОСОБЕННОСТИ:
- Количество проходов: O(log_N n) вместо O(log_2 n)
- Требует больше оперативной памяти для хранения указателей
- Эффективна при работе с внешними носителями
- В данной реализации используется 3-путевое слияние

ПРЕИМУЩЕСТВА:
- Меньшее количество фаз слияния
- Высокая эффективность на больших объемах данных
- Оптимальна для систем с ограниченной оперативной памятью";
        }
    }
}