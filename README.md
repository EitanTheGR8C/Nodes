# LinkChain

A C# console project about **linked lists**. It is built around a generic `Node<T>` class and includes a library of list algorithms (iterative and recursive), a set of loop-free recursive exercises with a test suite, circular lists, chains with cycles (tortoise and hare), a copy constructor, a generic `SimpleList<T>` class, polynomial operations, a generic `Stack<T>` and `Queue<T>` with a library of stack and queue algorithms, and a few "real-world" exercises (marathon runners, cards, perfumes) that use linked lists as their data structure.

## Project Structure

```
LinkChain/
├── Node.cs          # Generic Node<T> class + copy constructor
├── SimpleList.cs    # Generic list built on Node<T> (saved position + tail)
├── Stack.cs         # Generic stack built on Node<T>
├── Queue.cs         # Generic queue built on Node<T> (head + tail)
├── StackUtils.cs    # Stack exercises (build, size, sum, search, sort, reverse...)
├── QueueUtils.cs    # Queue exercises (build, size, sum, search, sort, merge, rotate...)
├── StackQueueUtils.cs # Mixed stack and queue exercises (Q20a to Q21) + Student, NumCount, Learner, ClassGroup
├── NodeUtils.cs     # List algorithms (build, print, sum, sort, merge, reverse...)
├── NodeUtilsRecursive.cs # Recursive list exercises (no loops)
├── NodeUtilsRecursiveTests.cs # Tests for NodeUtilsRecursive
├── NodesCircles.cs  # Circular linked list operations
├── ChainCycles.cs   # Chains with cycles - Floyd's tortoise and hare
├── Monomial.cs      # One polynomial term: factor and exponent
├── Polynomial.cs    # Sort, reduce, format, evaluate and add polynomials
├── PolynomialTests.cs # Polynomial checks and reference-model tests
├── TestUtils.cs     # Tests for the NodeUtils methods
├── Program.cs       # Main + test runners for every part of the project
├── Card.cs          # Card (number + color)
├── ItemMrtn.cs      # One marathon result (year + score)
├── MrtnRunner.cs    # A runner and a list of his results
├── MrtnRace.cs      # A race and a list of its runners
├── Perfume.cs       # A perfume and a list of its smells
└── Smell.cs         # One smell (essence, intensity, concentration)
```

## The `Node<T>` Class

| Member | Description |
| --- | --- |
| `Node(T value)` | Creates a node with no next node |
| `Node(T value, Node<T> next)` | Creates a node pointing to `next` |
| `Node(Node<T> node)` | **Copy constructor** - copies the whole chain |
| `GetValue()` / `SetValue(T)` | Read / change the value |
| `GetNext()` / `SetNext(Node<T>)` | Read / change the next node |
| `HasNext()` | `true` if there is a next node |

### Copy Constructor ("Constructive Copying Action")

`new Node<T>(node)` copies the node **and every node after it**. The new chain shares no nodes with the original. Values are copied by assignment: for reference-type values, the two chains still refer to the same value objects. Replacing a node value or changing a link in one chain does not change the other chain, but changing a shared value object can affect both.

```csharp
Node<int> original = NodeUtils.CreateListFromArray(new int[] { 4, 5, 10 });
Node<int> copy = new Node<int>(original);

copy.SetValue(1);
Console.WriteLine(original.GetValue()); // still 4
```

## What's Inside

### 1. List utilities - `NodeUtils.cs`
Most exercises have an iterative version and a recursive version (the recursive one ends with `R`, e.g. `SumList` / `SumListR`).

- **Build / print:** `CreateListFromArray`, `PrintList`
- **Compare / count / sum:** `CompareList`, `CountList`, `SumList`
- **Search:** `IsExist`, `MaxList`, `GetElement`
- **Check:** `IsSorted`, `IsBalanced`
- **Change:** `MakePositive`, `RemoveDuplicates`, `RemoveMax`, `RemoveMiddle`, `RemoveCommon`, `InsertAfterValue`
- **Sorted lists:** `Insert2SortedList`, `SortList`, `InsertionSort`, `MergeLists`, `Intersection`
- **Other:** `ReverseList`, `CountSequences`, `MaxNegativeSeq`, `PrintBetween`

`InsertionSort` sorts a list of integers in place by relinking the existing nodes. It takes O(n²) time in the worst case (O(n) for an already sorted list) and O(1) extra space. The head can change, so use the returned value: `head = NodeUtils.InsertionSort(head);`

### 2. Circular lists - `NodesCircles.cs`
`BuildCircle`, `MakeCircular`, `BreakCircle`, `PrintCircle`, `IsCircleChain`, `CountCircleChain`, `SumCircle`, `ContainsCircle`, `AddFirst`, `AddLast`, `AddSumsBetween`, `AddBeforeEven`, `RemoveFirst`, `RemoveLast`, `RemoveEvens`

### 3. Chains with cycles - `ChainCycles.cs`
A chain that may close into a cycle (a tail followed by a loop). `HasCycleFast` uses **Floyd's tortoise and hare**, with O(n) time and O(1) extra space. `HasCycle` instead keeps a list of visited node references. Both distinguish nodes by reference, not by stored value.

- **Build helpers:** `BuildChain(n)` builds 1->2->...->n, `MakeCycle(chain, k)` connects the last node back to node k
- **Cycle detection:** `HasCycle` (List-based) and `HasCycleFast` (tortoise and hare)
- **Measurements:** `CycleStart` (first node of the cycle), `TailLength`, `CycleLength`, `Length` (distinct nodes)
- **Print / fix:** `PrintChain` prints the cycle in parentheses, `BreakCycle` turns the chain linear
- **Challenge:** `Middle` finds the middle node of a linear chain in one pass

### 4. Marathon - `MrtnRace`, `MrtnRunner`, `ItemMrtn`
A race holds a list of runners, and each runner holds a list of results. `AddResult` adds a result to a runner by ID, and `CountConsecutiveRunners` counts runners who have run every year since they started (at least 3 years).

### 5. Cards - `Card`
`GroupCards` rearranges a list of cards so cards with the same number are next to each other.

### 6. Perfumes - `Perfume`, `Smell`
A perfume holds a list of smells. `Is100Percent` checks that the concentrations add up to 100, and `CommonSmells` builds a new list of smells that appear in both perfumes.

### 7. Polynomials - `Monomial.cs`, `Polynomial.cs`, `PolynomialTests.cs`
A polynomial is a `Node<Monomial>` chain. Each term stores an integer `factor` and a non-negative integer `exponent`.

- `Monomial` provides a constructor, getters/setters, and signed formatting such as `+5x^4`, `-x` or `+3`. A zero factor formats as `+0`.
- `PolynomialSort` sorts terms by descending exponent without combining or deleting them. It swaps complete Monomial values between existing nodes.
- `ReduceSortedPolynomial` combines adjacent equal exponents in an already sorted chain and removes terms whose factor is zero. It can change the head.
- `PolynomialToString` formats terms in their existing order with the prefix `f(x)=`. It does not sort or reduce. An empty chain formats as `f(x)=0`.
- `PrintPolynomial` prints the formatted polynomial followed by a newline.
- `CalcPolynomial` evaluates all terms at an integer x, using `Math.Pow`. An empty chain evaluates to 0.
- `AddPolynomial` sorts and reduces both inputs, then combines their terms in descending order, omitting zero sums.

Sorting, reduction and addition may change their input chains. Always use the returned head after these operations.

The assignment's input bounds are `|factor| <= 10`, `0 <= exponent <= 6`, `|x| <= 10` and at most 50 terms per input chain.

#### Example

```csharp
Monomial[] terms = {
    new Monomial(5, 4),
    new Monomial(1, 4),
    new Monomial(3, 1),
    new Monomial(5, 0)
};
Node<Monomial> poly = NodeUtils.CreateListFromArray(terms);
poly = Polynomial.PolynomialSort(poly);
poly = Polynomial.ReduceSortedPolynomial(poly);
Polynomial.PrintPolynomial(poly); // f(x)=+6x^4+3x+5
Console.WriteLine(Polynomial.CalcPolynomial(poly, 3)); // 500
```

#### Complexity

Here n and m are the input chain lengths. Extra working space excludes returned output nodes.

| Operation | Time | Extra working space |
| --- | --- | --- |
| PolynomialSort | O(n²), including already sorted input | O(1) |
| ReduceSortedPolynomial | O(n) | O(1) |
| AddPolynomial, including its sorting steps | O(n² + m²) | O(1), plus up to O(n+m) output space |

`PolynomialTests.RunAll()` runs checks for formatting, getters/setters, sorting, reduction, evaluation and addition. It includes deterministic examples, generated inputs and some output-reference checks. A passing summary is useful evidence, not a guarantee that every possible property was tested.

### 8. Recursive list exercises - `NodeUtilsRecursive.cs`, `NodeUtilsRecursiveTests.cs`
A set of exercises on `Node<T>` lists written **without loops**: all repetition is recursion. Unless an exercise says otherwise, the methods relink the existing nodes and do not create new ones. Where a method returns a list, use the returned head, because the first node can change.

| Method | What it does | Time | Space (call stack) |
| --- | --- | --- | --- |
| `RemoveAll(lst, x)` | Removes every node whose value is `x` | O(n) | O(n) |
| `Reverse<T>(lst)` | Reverses the list by changing links only | O(n) | O(n) |
| `MergeSorted(a, b)` | Merges two sorted lists; on equal values the node from `a` comes first | O(n + m) | O(n + m) |
| `RemoveDuplicates(lst)` | Keeps the first node of each value in a sorted list | O(n) | O(n) |
| `LongestAscRun(lst)` | Length of the longest strictly ascending run of neighbours | O(n) | O(n) |
| `AddOne(lst)` | Adds 1 to a number stored as digits, most significant first (at most one new node) | O(n) | O(n) |
| `AlternateSplit(lst, out odd, out even)` | Splits into the nodes in odd places and the nodes in even places | O(n) | O(n) |
| `RemoveNthFromEnd(lst, n)` | Removes the n-th node from the end in one pass (`1 <= n <= length`) | O(n) | O(n) |
| `IsPalindrome(lst)` | Checks a palindrome without changing the list (a `ref` parameter moves forward while the recursion returns) | O(n) | O(n) |
| `MergeSort(lst)` | Merge sort using `MergeSorted` and recursive `Length` and `Split` helpers | O(n log n) | O(n) |
| `MoveLast2First<T>(ls)` | Moves the last node to the front | O(n) | O(n) |
| `InsertionSortRecursive(head)` | Sorts the rest recursively, then inserts the first node into it | O(n²) worst case | O(n) |

Space is the depth of the call stack. For `MergeSort` the deepest stack comes from the helpers (`Length`, `MergeSorted`, `Split`), not from the halving, which is only about log n deep.

`NodeUtilsRecursiveTests.RunAll()` runs every method above on fixed examples (including an empty list and a single node) and on seeded random lists, and prints the number of passed and failed checks. It compares the result against a simple model, checks that the same node objects are reused (no new nodes, except the one extra node `AddOne` may create), and that `IsPalindrome` does not change the list. For `MergeSort` and `InsertionSortRecursive` it checks the sorted order and that no node is lost or created. A failing check prints the input, the expected list and the actual list. A passing summary is good evidence, not a proof for every possible input.

### 9. SimpleList - `SimpleList.cs`
A generic list class `SimpleList<T>` built on top of `Node<T>`. It keeps the head, the length, a saved position (for fast indexing) and a **tail** pointer (for fast adding at the end).

| Member | What it does | Time |
| --- | --- | --- |
| `Length` | Number of items | O(1) |
| `Append(val)` | Adds an item at the end, using `tail` (no walk to the end) | O(1) |
| `this[i]` get / set | Reads / changes item `i`. Out of range: get returns `default(T)`, set does nothing | O(1) if moving forward from the last access, otherwise O(i) |
| `IndexOf(item)` | Index of the first match, or -1 | O(n) |
| `Contains(item)` | `true` if the item is in the list | O(n) |
| `Insert(index, item)` | Inserts at `index` (0 to Length). Out of range: does nothing | O(1) at the start or end, otherwise O(index) |
| `RemoveAt(index)` | Removes the item at `index`. Out of range: does nothing | O(1) at the start, otherwise O(index) |
| `ToString()` | `Length: n` and then one item per line | O(n) |

#### How it works
- **Saved position (Part 2):** `GetNode(i)` remembers the last node it reached (`lastNode`, `lastIndex`). If the next index is the same or bigger, it continues from there instead of starting from the head. A loop that goes over the list in order is O(n) in total instead of O(n²).
- **Tail pointer (extra):** `tail` always points to the last node. `Append` and `Insert` at the end use it directly. `Insert` into an empty list sets it, and `RemoveAt` updates it when the last item is removed (`tail = prev`) or the list becomes empty (`tail = null`).
- **Reset after changes:** `Insert` and `RemoveAt` clear the saved position (`lastNode = null`, `lastIndex = 0`) because it may no longer be right.

```csharp
SimpleList<string> list = new SimpleList<string>();
list.Append("ophir");
list.Append("shavit");
list.Insert(1, "Cyber");   // ophir, Cyber, shavit
list.RemoveAt(0);          // Cyber, shavit
Console.WriteLine(list.IndexOf("shavit")); // 1
Console.Write(list);       // Length: 2 ...
```

#### Tests
`Test_SimpleListSpeed`, `Test_SimpleList`, `Test_NonSequential`, `Test_Bounds` and `Test_SimpleListExtra` check the class. The speed test sums a long list by index (about 2 ms with the saved position). The extra test prints `OK` for `IndexOf`, `Contains`, `Insert` (start, middle, end, out of range) and `RemoveAt` (start, middle, end, out of range).

### 10. Stack - `Stack.cs`
A generic `Stack<T>` built on `Node<T>`. `head` is the top of the stack.

| Member | What it does | Time |
| --- | --- | --- |
| `Stack()` | Creates an empty stack | O(1) |
| `IsEmpty()` | `true` if the stack has no items | O(1) |
| `Push(x)` | Adds `x` on top of the stack | O(1) |
| `Pop()` | Removes and returns the top value. Assumes the stack is not empty | O(1) |
| `Top()` | Returns the top value without removing it. Assumes the stack is not empty | O(1) |
| `ToString()` | The stack from top to bottom, for example `[3, 2, 1]` | O(n) |

`Pop` and `Top` do not check for an empty stack, so the caller has to check `IsEmpty` first.

### 11. Queue - `Queue.cs`
A generic `Queue<T>` built on `Node<T>`. It keeps `head` (the front) and `tail` (the back), so both ends are O(1).

| Member | What it does | Time |
| --- | --- | --- |
| `Queue()` | Creates an empty queue | O(1) |
| `IsEmpty()` | `true` if the queue has no items | O(1) |
| `Insert(x)` | Adds `x` at the end of the queue | O(1) |
| `Remove()` | Removes and returns the front value. Assumes the queue is not empty | O(1) |
| `Head()` | Returns the front value without removing it. Assumes the queue is not empty | O(1) |
| `ToString()` | The queue from the front, for example `[1, 2, 3]` | O(n) |

`Remove` sets `tail` to `null` when the queue becomes empty, so an empty queue never keeps an old tail.

### 12. Stack utilities - `StackUtils.cs`
The stack assignment: 20 questions, most of them with an iterative version and a recursive version (the recursive one ends with `Rec`). Every method has the five-line comment block with its time, space, parameters and return value.

- **Build / copy:** `CreateStackFromArray`, `Clone`
- **Size / sum:** `GetSize`, `GetSizeRec`, `Sum`, `SumRec`
- **Search / check:** `IsExist`, `IsExistRec`, `IsSorted`, `IsSortedRec`, `AreEqual`, `CountX`
- **Move items:** `SpilledOn`, `InsertBottom`, `InsertBottomRec`, `RemoveBottom`, `MoveTopToBottom`, `MoveBottomToTop`
- **Maximum:** `GetMax`, `RemoveMax`, `RemoveMaxRec`
- **By position:** `InsertAtPos`, `RemoveAtPos`
- **Sort / reverse:** `Reverse`, `BuildSorted`, `Sort`
- **Remove:** `RemoveAll`

Most methods leave the stack as it was: they work on a clone, or they pop the items and put them back in the same order. The methods that change the stack say so in their comment (`SpilledOn`, `InsertBottom`, `RemoveBottom`, `MoveTopToBottom`, `MoveBottomToTop`, `InsertAtPos`, `RemoveAtPos`, `Reverse`, `Sort`, `RemoveMax`, `RemoveAll`).

Time is O(n) for almost every method. The exceptions are `Sort` and `BuildSorted` (O(n²)), `AreEqual` (O(n + m)) and `InsertAtPos` / `RemoveAtPos` (O(size) in the worst case).

### 13. Queue utilities - `QueueUtils.cs`
The queue assignment: 19 questions, some of them with more than one version. Same comment style as `StackUtils`.

- **Build / copy / size:** `CreateQueueFromArray`, `Clone`, `Size`, `SizeSentinel`
- **Move between queues:** `SpillOn`
- **Sum / search / count:** `Sum`, `IsExist`, `Count`
- **Ends:** `Last`, `LastToHead`
- **By position:** `GetAt`, `InsertAt`, `RemoveAt`
- **Order:** `IsSorted`, `InsertSorted`, `Min`, `Max`, `RemoveMin`
- **Remove:** `RemoveAll`, `RemoveDuplicates`
- **Reverse, four ways:** `ReverseWithStack`, `ReverseWithList`, `ReverseWithArray`, `ReverseRec`
- **Sort / merge / rotate:** `Sort`, `SortedCopy`, `Merge`, `Rotate`

`Size` uses a helper queue and `SizeSentinel` uses a sentinel value, so neither has to know the size in advance. `Clone` also explains why `Queue<int> copy = q;` is not a clone: both names point at the same queue.

Most methods leave the queue as it was. The ones that change it say so: `SpillOn`, `LastToHead`, `InsertAt`, `RemoveAt`, `InsertSorted`, `RemoveMin`, `RemoveAll`, `RemoveDuplicates`, the four `Reverse` versions, `Sort`, `Merge` and `Rotate`.

Time is O(n) for most methods. `RemoveDuplicates`, `Sort` and `SortedCopy` are O(n²), and `Merge` is O(n + m).

### 14. Stack and queue exercises - `StackQueueUtils.cs`
The current assignment: eight questions from the sheet, each with the five-line comment block (`Time`, `Space`, `Gets`, `Returns`, `Explanation`). The four helper classes `Student`, `NumCount`, `Learner` and `ClassGroup` are in the same file.

| Method | Question | What it does | Time | Space |
| --- | --- | --- | --- | --- |
| `Spread` | 20a | Each `NumCount(num, count)` becomes `count` copies of `num` | O(n + k) | O(n + k) |
| `Compress` | 20b | Each run of equal values becomes one `NumCount` | O(n) | O(n) |
| `IsCrazy` | 34 | `true` if every run of equal values is longer than the run before it | O(n) | O(n) |
| `MergeToChain` | 1 | Merges a sorted queue and a sorted stack into one sorted chain, without duplicates | O(n + m) | O(n + m) |
| `IsInside` | 2 | `true` if the stack items appear next to each other in the queue | O(n * m) | O(n + m) |
| `TopStudents` | 16 | Every student with the highest grade, the student closest to the head of the queue on top | O(n) | O(k) |
| `GroupByClass` | 18 | A chain of `ClassGroup`, ordered by the first appearance of each class in the queue | O(n * c) | O(n) |
| `Improving` | 21 | The names of the learners whose last three grades are strictly increasing | O(n) | O(n) |

Here n and m are the numbers of items in the queue and in the stack, k is the number of items in the result, and c is the number of different classes.

Every method leaves its input as it was. `Spread`, `Compress`, `IsInside` and `MergeToChain` work on clones (`IsInside` copies both inputs into arrays, `MergeToChain` clones the queue and the stack). `IsCrazy` moves the items into a temporary queue while it checks them and then moves them back, so it goes over the queue once. `TopStudents`, `GroupByClass` and `Improving` use a marker: an extra student or learner is put at the end of the queue, the method rotates the queue until the marker comes back to the front, and then removes the marker, so the queue is read once and ends up in its original order. `TopStudents` does that because the sheet asks for one pass.

A null input returns `null` or `false`. An empty queue returns an empty stack or queue, `true` for `IsCrazy`, and `null` from `GroupByClass` and `Improving`. `MergeToChain` also returns `null` if either input is null.

`TestAllStackQueue()` in the "Stack Queue" region of `Program.cs` runs one test method per question: `TestSpread`, `TestCompress`, `TestIsCrazy`, `TestMergeToChain`, `TestIsInside`, `TestTopStudents`, `TestGroupByClass` and `TestImproving`. Each check prints `PASS` or `FAIL` through `CheckStackQueue`, and every question ends with a combined check.

## Running the Project

The repository currently contains source files but no `.sln` or `.csproj`. Use the existing local LinkChain project in Visual Studio, or add the source files to a compatible C# Console App project. When creating a new project, replace its generated entry-point code with this project's `Program.cs` rather than keeping two entry points. Some existing files use .NET Framework-specific namespaces, so a .NET Framework Console App is the closest match for the current sources.

The current `Main` runs the stack and queue exercises:

```csharp
static void Main(string[] args)
{
    TestAllStackQueue();
}
```

Older test calls remain commented out in `Program.cs`. To work on another section, disable the current call and enable the corresponding older test call, such as `PolynomialTests.RunAll()`, `TestChainCycles()`, `TestAllStack()` or `TestUtils.RunAll()`.

`TestChainCycles()` covers linear and cyclic chains, cycle measurements, breaking cycles and finding a middle node.

### Copy constructor tests
`Test_Node()` prints `OK` for every check that passes. It checks that the copy has the same values, a different head, and no shared nodes, that the copy and the original don't affect each other, and that copying a single node and copying a copy both work.

## Author

Eitan
