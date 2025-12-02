using System;
using System.Collections.Generic;
using System.Linq;

namespace ExternalSortVisualization.Algorithms
{
    public class NaturalMergeSort : IExternalSortAlgorithm
    {
        public List<SortStep> Sort(List<int> data)
        {
            var steps = new List<SortStep>();

            if (data.Count == 0) return steps;

            var mainFile = new List<int>(data);
            var auxFile1 = new List<int>();
            var auxFile2 = new List<int>();

            AddStep(steps, "НАЧАЛО СОРТИРОВКИ",
                   mainFile, auxFile1, auxFile2,
                   $"НАЧАЛО ПРОЦЕССА ЕСТЕСТВЕННОЙ СОРТИРОВКИ СЛИЯНИЕМ\r\n\r\n" +
                   $"Исходный массив: {string.Join(", ", data)}\r\n" +
                   $"Количество элементов: {data.Count}\r\n\r\n" +
                   $"Созданы рабочие файлы:\r\n" +
                   $" - Основной файл: для хранения текущего состояния данных\r\n" +
                   $" - Вспомогательный B и C: для распределения естественных серий\r\n\r\n" +
                   $"АЛГОРИТМ:\r\n" +
                   $"1. Определение естественных серий (упорядоченных последовательностей)\r\n" +
                   $"2. Распределение серий по вспомогательным файлам\r\n" +
                   $"3. Слияние серий обратно в основной файл\r\n" +
                   $"4. Повторение до тех пор, пока не останется одна серия");

            int phase = 1;
            bool isSorted = false;

            while (!isSorted)
            {
                AddStep(steps, $"ФАЗА {phase}: РАСПРЕДЕЛЕНИЕ - НАЧАЛО",
                       mainFile, auxFile1, auxFile2,
                       $"ФАЗА {phase}: РАСПРЕДЕЛЕНИЕ ЕСТЕСТВЕННЫХ СЕРИЙ\r\n\r\n" +
                       $"Цель: определить и распределить естественные серии\r\n\r\n" +
                       $"Естественная серия - максимальная упорядоченная последовательность\r\n" +
                       $"Признак конца серии: текущий элемент меньше предыдущего\r\n\r\n" +
                       $"Серии распределяются поочередно между файлами B и C");

                // Распределяем естественные серии
                DistributeNaturalRuns(mainFile, auxFile1, auxFile2, steps, phase);

                AddStep(steps, $"ФАЗА {phase}: СЛИЯНИЕ - НАЧАЛО",
                       mainFile, auxFile1, auxFile2,
                       $"ФАЗА {phase}: СЛИЯНИЕ СЕРИЙ\r\n\r\n" +
                       $"Цель: объединить серии из файлов B и C в основной файл\r\n\r\n" +
                       $"Принцип слияния:\r\n" +
                       $" - Сравниваются текущие элементы из обоих файлов\r\n" +
                       $" - Выбирается меньший элемент\r\n" +
                       $" - Процесс продолжается до конца обеих серий\r\n" +
                       $" - Затем начинается слияние следующей пары серий");

                // Сливаем серии обратно
                isSorted = MergeNaturalRuns(mainFile, auxFile1, auxFile2, steps, phase);

                phase++;

                AddStep(steps, $"ФАЗА {phase - 1} - ЗАВЕРШЕНИЕ",
                       mainFile, auxFile1, auxFile2,
                       $"ФАЗА {phase - 1} ЗАВЕРШЕНА\r\n\r\n" +
                       $"Результат фазы:\r\n" +
                       $" - Основной файл: {mainFile.Count} элементов\r\n" +
                       $" - Вспомогательный B: {auxFile1.Count} элементов\r\n" +
                       $" - Вспомогательный C: {auxFile2.Count} элементов\r\n\r\n" +
                       $"Статус сортировки: {(isSorted ? "ОТСОРТИРОВАНО" : "НЕОБХОДИМЫ ДОПОЛНИТЕЛЬНЫЕ ФАЗЫ")}");
            }

            AddStep(steps, "СОРТИРОВКА ЗАВЕРШЕНА",
                   mainFile, auxFile1, auxFile2,
                   $"ПРОЦЕСС СОРТИРОВКИ УСПЕШНО ЗАВЕРШЕН\r\n\r\n" +
                   $"Результирующий отсортированный массив: {string.Join(", ", mainFile)}\r\n" +
                   $"Количество элементов: {mainFile.Count}\r\n" +
                   $"Количество фаз: {phase - 1}\r\n\r\n" +
                   $"Проверка сортировки: {(IsSorted(mainFile) ? "УСПЕШНО - все элементы в порядке возрастания" : "ОШИБКА - массив не отсортирован")}\r\n\r\n" +
                   $"Общее количество шагов алгоритма: {steps.Count}");

            return steps;
        }

        private void DistributeNaturalRuns(List<int> source, List<int> aux1, List<int> aux2,
                                         List<SortStep> steps, int phase)
        {
            aux1.Clear();
            aux2.Clear();

            if (source.Count == 0) return;

            int currentOutput = 0; // 0 - aux1, 1 - aux2
            int seriesCount = 1;
            aux1.Add(source[0]);

            AddStep(steps, $"ФАЗА {phase}: НАЧАЛО ПЕРВОЙ СЕРИИ",
                   source, aux1, aux2,
                   $"НАЧАЛО РАСПРЕДЕЛЕНИЯ СЕРИЙ\r\n\r\n" +
                   $"Первая серия начинается в файле B\r\n" +
                   $"Первый элемент: {source[0]}\r\n\r\n" +
                   $"Текущий выходной файл: B",
                   highlightFile: "Основной файл", highlightIndex: 0);

            for (int i = 1; i < source.Count; i++)
            {
                // Если текущий элемент меньше предыдущего, начинаем новую серию
                if (source[i] < source[i - 1])
                {
                    currentOutput = 1 - currentOutput;
                    seriesCount++;

                    AddStep(steps, $"ФАЗА {phase}: НОВАЯ СЕРИЯ {seriesCount}",
                           source, aux1, aux2,
                           $"ОБНАРУЖЕНА НОВАЯ СЕРИЯ\r\n\r\n" +
                           $"Элемент {source[i]} меньше предыдущего {source[i - 1]}\r\n" +
                           $"Завершена серия {seriesCount - 1}, начинается серия {seriesCount}\r\n\r\n" +
                           $"Новый выходной файл: {(currentOutput == 0 ? "B" : "C")}\r\n\r\n" +
                           $"Прогресс: {i}/{source.Count} элементов обработано",
                           highlightFile: "Основной файл", highlightIndex: i);
                }

                if (currentOutput == 0)
                {
                    aux1.Add(source[i]);
                    AddStep(steps, $"ФАЗА {phase}: ДОБАВЛЕНИЕ В СЕРИЮ {seriesCount}",
                           source, aux1, aux2,
                           $"ДОБАВЛЕНИЕ ЭЛЕМЕНТА В СЕРИЮ {seriesCount}\r\n\r\n" +
                           $"Элемент: {source[i]}\r\n" +
                           $"Файл: B\r\n" +
                           $"Серия: {seriesCount}\r\n" +
                           $"Причина: {(i > 0 && source[i] >= source[i - 1] ? "продолжение серии" : "начало новой серии")}\r\n\r\n" +
                           $"Прогресс: {i + 1}/{source.Count} элементов распределено",
                           highlightFile: "Основной файл", highlightIndex: i,
                           highlightAuxFile: "Вспомогательный B", highlightAuxIndex: aux1.Count - 1);
                }
                else
                {
                    aux2.Add(source[i]);
                    AddStep(steps, $"ФАЗА {phase}: ДОБАВЛЕНИЕ В СЕРИЮ {seriesCount}",
                           source, aux1, aux2,
                           $"ДОБАВЛЕНИЕ ЭЛЕМЕНТА В СЕРИЮ {seriesCount}\r\n\r\n" +
                           $"Элемент: {source[i]}\r\n" +
                           $"Файл: C\r\n" +
                           $"Серия: {seriesCount}\r\n" +
                           $"Причина: {(i > 0 && source[i] >= source[i - 1] ? "продолжение серии" : "начало новой серии")}\r\n\r\n" +
                           $"Прогресс: {i + 1}/{source.Count} элементов распределено",
                           highlightFile: "Основной файл", highlightIndex: i,
                           highlightAuxFile: "Вспомогательный C", highlightAuxIndex: aux2.Count - 1);
                }
            }

            source.Clear();

            AddStep(steps, $"ФАЗА {phase}: РАСПРЕДЕЛЕНИЕ ЗАВЕРШЕНО",
                   source, aux1, aux2,
                   $"РАСПРЕДЕЛЕНИЕ СЕРИЙ ЗАВЕРШЕНО\r\n\r\n" +
                   $"Итоги распределения:\r\n" +
                   $" - Обнаружено серий: {seriesCount}\r\n" +
                   $" - Файл B: {aux1.Count} элементов, {GetSeriesInfo(aux1)} серий\r\n" +
                   $" - Файл C: {aux2.Count} элементов, {GetSeriesInfo(aux2)} серий\r\n\r\n" +
                   $"Основной файл очищен для приема результатов слияния");
        }

        private bool MergeNaturalRuns(List<int> destination, List<int> aux1, List<int> aux2,
                                    List<SortStep> steps, int phase)
        {
            destination.Clear();
            int i = 0, j = 0;
            int mergeCount = 0;
            var seriesInfo = new List<string>();

            while (i < aux1.Count || j < aux2.Count)
            {
                mergeCount++;
                int elementsInMerge = 0;
                int startI = i, startJ = j;

                AddStep(steps, $"ФАЗА {phase}: СЛИЯНИЕ {mergeCount} - НАЧАЛО",
                       destination, aux1, aux2,
                       $"НАЧАЛО СЛИЯНИЯ {mergeCount}\r\n\r\n" +
                       $"Текущие позиции:\r\n" +
                       $" - Файл B: элемент {i} из {aux1.Count}\r\n" +
                       $" - Файл C: элемент {j} из {aux2.Count}\r\n\r\n" +
                       $"Цель: слить следующую пару серий в основной файл",
                       highlightFile1: "Вспомогательный B", highlightIndex1: i,
                       highlightFile2: "Вспомогательный C", highlightIndex2: j);

                // Сливаем одну пару серий
                while (i < aux1.Count || j < aux2.Count)
                {
                    if (i < aux1.Count && j < aux2.Count)
                    {
                        if (aux1[i] <= aux2[j])
                        {
                            // Создаем шаг с сравнением
                            var compInfo = new ComparisonInfo
                            {
                                File1Name = "Вспомогательный B",
                                File1Index = i,
                                File1Value = aux1[i],
                                File2Name = "Вспомогательный C",
                                File2Index = j,
                                File2Value = aux2[j],
                                Result = $"Выбран элемент {aux1[i]} из файла B ({aux1[i]} ≤ {aux2[j]})"
                            };

                            AddStep(steps, $"ФАЗА {phase}: ВЫБОР ИЗ B",
                                   destination, aux1, aux2,
                                   $"СРАВНЕНИЕ ЭЛЕМЕНТОВ:\r\n\r\n" +
                                   $" - Файл B[{i}]: {aux1[i]}\r\n" +
                                   $" - Файл C[{j}]: {aux2[j]}\r\n\r\n" +
                                   $"Решение: выбран элемент {aux1[i]} из файла B\r\n\r\n" +
                                   $"Причина: элемент меньше или равен\r\n\r\n" +
                                   $"Прогресс слияния {mergeCount}:\r\n" +
                                   $" - Слито элементов: {elementsInMerge}\r\n" +
                                   $" - Всего в основном файле: {destination.Count}",
                                   highlightFile1: "Вспомогательный B", highlightIndex1: i,
                                   highlightFile2: "Вспомогательный C", highlightIndex2: j,
                                   comparisonInfo: compInfo);

                            destination.Add(aux1[i]);
                            elementsInMerge++;
                            i++;
                        }
                        else
                        {
                            // Создаем шаг с сравнением
                            var compInfo = new ComparisonInfo
                            {
                                File1Name = "Вспомогательный B",
                                File1Index = i,
                                File1Value = aux1[i],
                                File2Name = "Вспомогательный C",
                                File2Index = j,
                                File2Value = aux2[j],
                                Result = $"Выбран элемент {aux2[j]} из файла C ({aux2[j]} < {aux1[i]})"
                            };

                            AddStep(steps, $"ФАЗА {phase}: ВЫБОР ИЗ C",
                                   destination, aux1, aux2,
                                   $"СРАВНЕНИЕ ЭЛЕМЕНТОВ:\r\n\r\n" +
                                   $" - Файл B[{i}]: {aux1[i]}\r\n" +
                                   $" - Файл C[{j}]: {aux2[j]}\r\n\r\n" +
                                   $"Решение: выбран элемент {aux2[j]} из файла C\r\n\r\n" +
                                   $"Причина: элемент меньше\r\n\r\n" +
                                   $"Прогресс слияния {mergeCount}:\r\n" +
                                   $" - Слито элементов: {elementsInMerge}\r\n" +
                                   $" - Всего в основном файле: {destination.Count}",
                                   highlightFile1: "Вспомогательный B", highlightIndex1: i,
                                   highlightFile2: "Вспомогательный C", highlightIndex2: j,
                                   comparisonInfo: compInfo);

                            destination.Add(aux2[j]);
                            elementsInMerge++;
                            j++;
                        }
                    }
                    else if (i < aux1.Count)
                    {
                        AddStep(steps, $"ФАЗА {phase}: КОПИРОВАНИЕ ИЗ B",
                               destination, aux1, aux2,
                               $"КОПИРОВАНИЕ ОСТАТКА СЕРИИ\r\n\r\n" +
                               $" - Файл B[{i}]: {aux1[i]}\r\n" +
                               $" - Файл C: закончился\r\n\r\n" +
                               $"Решение: скопирован элемент {aux1[i]} из файла B\r\n\r\n" +
                               $"Причина: в файле C больше нет элементов для сравнения\r\n\r\n" +
                               $"Прогресс слияния {mergeCount}:\r\n" +
                               $" - Слито элементов: {elementsInMerge}\r\n" +
                               $" - Всего в основном файле: {destination.Count}",
                               highlightFile: "Вспомогательный B", highlightIndex: i);

                        destination.Add(aux1[i]);
                        elementsInMerge++;
                        i++;
                    }
                    else
                    {
                        AddStep(steps, $"ФАЗА {phase}: КОПИРОВАНИЕ ИЗ C",
                               destination, aux1, aux2,
                               $"КОПИРОВАНИЕ ОСТАТКА СЕРИИ\r\n\r\n" +
                               $" - Файл B: закончился\r\n" +
                               $" - Файл C[{j}]: {aux2[j]}\r\n\r\n" +
                               $"Решение: скопирован элемент {aux2[j]} из файла C\r\n\r\n" +
                               $"Причина: в файле B больше нет элементов для сравнения\r\n\r\n" +
                               $"Прогресс слияния {mergeCount}:\r\n" +
                               $" - Слито элементов: {elementsInMerge}\r\n" +
                               $" - Всего в основном файле: {destination.Count}",
                               highlightFile: "Вспомогательный C", highlightIndex: j);

                        destination.Add(aux2[j]);
                        elementsInMerge++;
                        j++;
                    }

                    // Проверяем границы серий
                    if ((i > 0 && i < aux1.Count && aux1[i] < aux1[i - 1]) ||
                        (j > 0 && j < aux2.Count && aux2[j] < aux2[j - 1]))
                    {
                        break; // Конец текущей пары серий
                    }
                }

                seriesInfo.Add($"Слияние {mergeCount}: {elementsInMerge} элементов (B:{startI}-{i - 1}, C:{startJ}-{j - 1})");

                AddStep(steps, $"ФАЗА {phase}: СЛИЯНИЕ {mergeCount} - ЗАВЕРШЕНИЕ",
                       destination, aux1, aux2,
                       $"СЛИЯНИЕ {mergeCount} ЗАВЕРШЕНО\r\n\r\n" +
                       $"Итоги слияния {mergeCount}:\r\n" +
                       $" - Слито элементов: {elementsInMerge}\r\n\r\n" +
                       $" - Осталось в файле B: {Math.Max(0, aux1.Count - i)} элементов\r\n" +
                       $" - Осталось в файле C: {Math.Max(0, aux2.Count - j)} элементов\r\n\r\n" +
                       $" - Всего в основном файле: {destination.Count} элементов");
            }

            // Проверяем, отсортирован ли результат
            bool sorted = IsSorted(destination);
            AddStep(steps, $"ФАЗА {phase}: ПРОВЕРКА СОРТИРОВКИ",
                   destination, aux1, aux2,
                   $"ПРОВЕРКА РЕЗУЛЬТАТА ФАЗЫ {phase}\r\n\r\n" +
                   $"Основной файл: {destination.Count} элементов\r\n\r\n" +
                   $"Статус сортировки: {(sorted ? "ОТСОРТИРОВАНО" : "НЕОТСОРТИРОВАНО")}\r\n" +
                   $"Количество слияний в фазе: {mergeCount}\r\n\r\n" +
                   $"Информация о сериях:\r\n{string.Join("\r\n", seriesInfo)}");

            return sorted;
        }

        private string GetSeriesInfo(List<int> file)
        {
            if (file.Count == 0) return "0";
            int series = 1;
            for (int i = 1; i < file.Count; i++)
            {
                if (file[i] < file[i - 1])
                    series++;
            }
            return series.ToString();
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
                           List<int> mainFile, List<int> auxFile1, List<int> auxFile2,
                           string detailedExplanation,
                           string highlightFile = null, int highlightIndex = -1,
                           string highlightAuxFile = null, int highlightAuxIndex = -1,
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

            // Основной файл
            step.Files.Add(CreateFileState("Основной файл", mainFile, true,
                highlightFile == "Основной файл" ? highlightIndex : -1,
                highlightFile == "Основной файл" ? "←" : null));

            // Вспомогательный B
            step.Files.Add(CreateFileState("Вспомогательный B", auxFile1, auxFile1.Count > 0,
                highlightFile == "Вспомогательный B" ? highlightIndex :
                highlightAuxFile == "Вспомогательный B" ? highlightAuxIndex :
                highlightFile1 == "Вспомогательный B" ? highlightIndex1 :
                highlightFile2 == "Вспомогательный B" ? highlightIndex2 : -1,
                (highlightFile == "Вспомогательный B" || highlightAuxFile == "Вспомогательный B" ||
                 highlightFile1 == "Вспомогательный B" || highlightFile2 == "Вспомогательный B") ? "←" : null));

            // Вспомогательный C
            step.Files.Add(CreateFileState("Вспомогательный C", auxFile2, auxFile2.Count > 0,
                highlightFile == "Вспомогательный C" ? highlightIndex :
                highlightAuxFile == "Вспомогательный C" ? highlightAuxIndex :
                highlightFile1 == "Вспомогательный C" ? highlightIndex1 :
                highlightFile2 == "Вспомогательный C" ? highlightIndex2 : -1,
                (highlightFile == "Вспомогательный C" || highlightAuxFile == "Вспомогательный C" ||
                 highlightFile1 == "Вспомогательный C" || highlightFile2 == "Вспомогательный C") ? "←" : null));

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
            return @"ЕСТЕСТВЕННАЯ СОРТИРОВКА СЛИЯНИЕМ

ОСНОВНАЯ ИДЕЯ:
Алгоритм использует естественные упорядоченные последовательности (серии) 
в исходных данных, что может сократить количество необходимых слияний.

ПРИНЦИП РАБОТЫ:
1. ОПРЕДЕЛЕНИЕ СЕРИЙ - Данные разбиваются на естественные упорядоченные последовательности
2. РАСПРЕДЕЛЕНИЕ - Серии поочередно распределяются по двум вспомогательным файлам
3. СЛИЯНИЕ - Серии из обоих файлов сливаются в более длинные упорядоченные последовательности
4. ПОВТОРЕНИЕ - Процесс повторяется до тех пор, пока не останется одна серия

ОСОБЕННОСТИ:
- Количество фаз зависит от исходной упорядоченности данных
- В лучшем случае: O(n) при уже отсортированных данных
- В худшем случае: O(n log n)
- Адаптивный алгоритм

ПРЕИМУЩЕСТВА:
- Эффективна для частично отсортированных данных
- Меньшее количество операций при благоприятных условиях
- Естественное поведение на реальных данных";
        }
    }
}