# Алгоритмы и анализ сложности

[English](README.md) · **Русский**

Здесь я собрал реализации алгоритмов и структур данных на C# и 29 задач из трёх домашних работ по курсу «Алгоритмы и анализ сложности». Для проверки решений есть тесты, для измерения времени выполнения — бенчмарки на BenchmarkDotNet.

## По одной задаче из каждой работы

| Работа | Задача | Проверка |
| --- | --- | --- |
 · [Отчёт (DOCX)](docs/Homework1.docx) |
 · [Отчёт (DOCX)](docs/Homework2.docx) |
 · [Отчёт (DOCX)](docs/Homework3.docx) |

### Почему проверка кучи занимает O(n)

В массиве `[1, 3, 2, 7, 5]` достаточно проверить два элемента. Корень `1` не больше своих детей `3` и `2`, а `3` не больше `7` и `5`. Остальные элементы — листья. Если заменить `5` на `2`, проверка остановится на паре `3 > 2`.

Метод [Solve(int\[\])](Homework1/Task25.cs) сравнивает каждого родителя максимум с двумя детьми. В худшем случае он проходит по всем родителям за **O(n)** времени и использует **O(1)** дополнительной памяти.

## Реализации на C#

- **Сортировки** — [MergeSort](Algorithms/Algorithms/Sorters/MergeSort.cs) · [QuickSortInPlace](Algorithms/Algorithms/Sorters/QuickSortInPlace.cs) · [HeapSort](Algorithms/Algorithms/Sorters/HeapSort.cs) · [CountingSort](Algorithms/Algorithms/Sorters/CountingSort.cs) · [RadixSort](Algorithms/Algorithms/Sorters/RadixSort.cs)
- **Стек и очереди** — [Stack](Algorithms/Structures/Stack.cs) · [Queue](Algorithms/Structures/Queue.cs) · [PriorityQueue](Algorithms/Structures/PriorityQueue.cs)
- **Дерево поиска и куча** — [Bst](Algorithms/Structures/Bst.cs) · [BinaryHeap](Algorithms/Structures/BinaryHeap.cs)
- **Хеширование** — [HashSet](Algorithms/Structures/HashSet.cs) · [HashTableChaining](Algorithms/Structures/HashTableChaining.cs)
- **Графы** — [обходы в ширину и глубину, матрица смежности](Algorithms/Structures/Graph.cs)

## Сборка и тесты

Установите .NET 10 SDK и выполните команды из корня репозитория.

```sh
dotnet build AlgorithmsAndComplexity.sln
dotnet test AlgorithmsAndComplexity.sln
```

## Замеры производительности

Для запуска замера по задаче 25 из первой работы выполните

```sh
dotnet run -c Release --project Benchmark
```

В каждом проекте конкретный класс для запуска задаётся в `BenchmarkRunner.Run<T>()`. Чтобы измерить другую задачу, поменяйте тип `T` в соответствующем файле.

[Benchmark/Program.cs](Benchmark/Program.cs) · [Homework2/Program.cs](Homework2/Program.cs) · [Homework3/Program.cs](Homework3/Program.cs)
