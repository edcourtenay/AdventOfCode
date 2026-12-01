# Extension Methods Organization

The extension methods are organized from a single monolithic `EnumerableExtensions.cs` file into focused, cohesive classes organized in the `Extensions` folder.

## Structure

### 📂 Extensions Folder (`src/AdventOfCode.Solutions/Extensions/`)

All classes live in the `AdventOfCode.Solutions.Extensions` namespace.

#### 1. **StringExtensions.cs**
- **Purpose**: String manipulation and parsing
- **Methods**:
  - `ToLines()` - Splits string into lines (handles `\n`, `\r`, and `\r\n`)
  - `ToLines<T>(Func<string, T>)` - Parses each line using selector
  - `ToLines<TResult>(Func<string, int, TResult>)` - Parses lines with index
  - `ParseLines<T>()` - Parses each line as `T` via `ISpanParsable<T>` (eager, no per-line string allocation)
  - `ParseLines<T>(SpanFunc<T>)` - Projects each line's `ReadOnlySpan<char>` to a value (eager, allocation-free)
- **Types**: `SpanFunc<TResult>` - span-based selector delegate; required because `Func<T, TResult>` cannot accept a ref struct parameter

#### 2. **ChunkingExtensions.cs**
- **Purpose**: Breaking sequences into chunks
- **Methods**:
  - `ChunkBy(Func<T, bool>)` - Splits sequence using predicate
  - `ToSequences(Func<T, bool>)` - Groups elements into sequences

#### 3. **WindowingExtensions.cs**
- **Purpose**: Sliding window and pairwise operations
- **Methods**:
  - `Window(int, bool)` - Non-overlapping windows
  - `SlidingWindow(int)` - Overlapping sliding windows
  - `Pairwise()` - Creates pairs of consecutive elements

#### 4. **AggregationExtensions.cs**
- **Purpose**: Aggregation and reduction operations
- **Methods**:
  - `MinMax()` - Finds both min and max in one pass
  - `MinMax(IComparer<T>)` - With custom comparer
  - `MinMaxBy<TValue>(Func<T, TValue>)` - Projects then finds min/max

#### 5. **CombinatorialExtensions.cs**
- **Purpose**: Combinatorial operations
- **Methods**:
  - `Combinations(int)` - Generates all combinations of specified width
  - `Permutations()` - Generates all permutations of a sequence

#### 6. **SequenceExtensions.cs**
- **Purpose**: General sequence operations
- **Methods**:
  - `Flatten(Func<T, IEnumerable<T>>)` - Recursive flattening (iterative, post-order)
  - `TakeUntil(Func<T, bool>)` - Takes elements until predicate is true
  - `Pivot()` - Transposes 2D sequences
  - `ToEnumerable<T>()` - Converts single item to enumerable

#### 7. **RangeExtensions.cs**
- **Purpose**: Interval arithmetic on `(T from, T to)` tuples of integer types
- **Methods**:
  - `Contains(T)` - Value-in-range check
  - `Intersects((T, T))` - Overlap check
  - `ExcludeRange((T, T))` - Subtracts one range from another (single range)
  - `ExcludeRange((T, T))` / `ExcludeRanges(IEnumerable<(T, T)>)` - Subtracts from a sequence of ranges (sorted sweep, non-mutating)
  - `Merge()` - Merges overlapping/adjacent ranges (non-mutating)
  - `RangeLength()` - Inclusive length, overflow-safe where possible

## Conventions

- Argument validation (`size`, `width`) throws eagerly, even though the returned sequences are lazy.
- Operations that sort internally always work on copies — caller-supplied arrays are never mutated.
- Empty input sequences never throw from aggregation-free operations; `MinMax` throws on empty input, matching LINQ behavior.

## Benefits of This Organization

### ✅ Improved Discoverability
Each extension class has a clear, focused purpose making it easier to find the right method.

### ✅ Better Maintainability
Related methods are grouped together, making it easier to:
- Add new methods in the right place
- Find and fix bugs
- Understand dependencies

### ✅ Cleaner Code Structure
- Small, focused files
- Single Responsibility Principle
- Easier to review and test

### ✅ Logical Grouping
Methods are organized by:
- **Data type** (String)
- **Operation type** (Chunking, Windowing, Aggregation)
- **Purpose** (Combinatorial, Sequence manipulation, Range arithmetic)
