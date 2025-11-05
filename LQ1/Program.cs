

using LQ1;
using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

#region Restriction Operators

#region q1

var res1 = ListGenerator.ProductList
         .Where(p => p.UnitsInStock <= 0);
var query1 = from p in ListGenerator.ProductList
             where p.UnitsInStock <= 0
             select p;
// Time Complexity = O(n) 
// Space Complexity = O(1)
#endregion

#region q2
var res2 = ListGenerator.ProductList
         .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
var query2 = from p in ListGenerator.ProductList
             where p.UnitsInStock > 0 && p.UnitPrice > 3
             select p;
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q3
string[] Arr =
{
    "zero",   // value = 0
    "one",    // value = 1
    "two",    // value = 2
    "three",  // value = 3
    "four",   // value = 4
    "five",   // value = 5
    "six",    // value = 6
    "seven",  // value = 7
    "eight",  // value = 8
    "nine"    // value = 9
};
var res3 = Arr
         .Select((value, index) => new { value, index })
         .Where(x => x.value.Length < x.index)
         .Select(x => x.value);

// Not translatable to SQL (client-side evaluation)
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q4
string[] Arr2 = {
    "zero",   // length = 4
    "one",    // length = 3
    "two",    // length = 3
    "three",  // length = 5
    "four",   // length = 4
    "five",   // length = 4
    "six",    // length = 3
    "seven",  // length = 5
    "eight",  // length = 5
    "nine"    // length = 4
};

var res4 = Arr2
          .OrderBy(s => s.Length)
          .ThenBy(s => s);

var query4 = from s in Arr2
             orderby s.Length, s
             select s;
// Time Complexity = O(n log n) -  لأن أي sorting بواسطة LINQ → يعتمد على خوارزمية QuickSort / MergeSort داخليًا.
// Space Complexity = O(n)
#endregion

#region q5
string[] Arr3 = {
    "aPPLE",
    "AbAcUs",
    "bRaNcH",
    "BlUeBeRrY",
    "ClOvEr",
    "cHeRry"
};

var res5 = Arr3
          .OrderBy(s => s.Length)
          .ThenBy(s => s, StringComparer.OrdinalIgnoreCase);
var query5 = from s in Arr3
             orderby s.Length, s.ToUpper()
             select s;
// Time Complexity = O(n log n) -  لأن أي sorting بواسطة LINQ → يعتمد على خوارزمية QuickSort / MergeSort داخليًا.
// Space Complexity = O(n)

#endregion

#region q6
var res6 = ListGenerator.ProductList
          .OrderBy(p => p.Category)
          .ThenByDescending(p => p.UnitPrice);
var query6 = from p in ListGenerator.ProductList
             orderby p.Category, p.UnitPrice descending
             select p;
// Time Complexity = O(n log n) -  لأن أي sorting بواسطة LINQ → يعتمد على خوارزمية QuickSort / MergeSort داخليًا.
// Space Complexity = O(n)
#endregion

#region q7
string[] Arr4 = {
    "aPPLE",
    "AbAcUs",
    "bRaNcH",
    "BlUeBeRrY",
    "ClOvEr",
    "cHeRry"
};

var res7 = Arr4
          .OrderBy(s => s.Length)
          .ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);
var query7 = from s in Arr4
             orderby s.Length, s.ToUpper() descending
             select s;
// Time Complexity = O(n log n) -  لأن أي sorting بواسطة LINQ → يعتمد على خوارزمية QuickSort / MergeSort داخليًا.
// Space Complexity = O(n)
#endregion

#region q8
string[] Arr5 = {
    "zero",
    "one",
    "two",
    "three",
    "four",
    "five",
    "six",
    "seven",
    "eight",
    "nine"
};

var res8 = Arr5
           .Where(s => s[1] == 'i')
           .Reverse();
var query8 = from s in Arr5
             where s[1] == 'i'
             select s;
// Time Complexity = O(n) // لأن Where + Reverse كل واحدة O(n)
// Space Complexity = O(n)


#endregion

#endregion

#region Transformation Operators

#region q1
var resT1 = ListGenerator.ProductList
          .Select(p => p.Name);

var queryT1 = from p in ListGenerator.ProductList
              select p.Name;
;
// Time Complexity = O(n)
// Space Complexity = O(n)

#endregion

#region q2
string[] words = {
    "aPPLE",
    "BlUeBeRrY",
    "cHeRry"
};

var resT2 = words
          .Select(w => new
          {
              Upper = w.ToUpper(),
              Lower = w.ToLower()
          });
var queryT2 = from w in words
              select new
              {
                  Upper = w.ToUpper(),
                  Lower = w.ToLower()
              };
// Time Complexity = O(n)
// Space Complexity = O(n)

#endregion

#region q3
var resT3 = ListGenerator.ProductList
          .Select(p => new
          {
              p.Name,
              p.Category,
              Price = p.UnitPrice
          });
var queryT3 = from p in ListGenerator.ProductList
              select new
              {
                  p.Name,
                  p.Category,
                  Price = p.UnitPrice
              };
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q4
int[] Arr6 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var resT4 = Arr6
          .Select((value, index) => new
          {
              Number = value,
              InPlace = value == index
          });
var queryT4 = from value in Arr6.Select((v, i) => new { v, i })
              select new
              {
                  Number = value.v,
                  InPlace = value.v == value.i
              };
foreach (var item in resT4)
{
    Console.WriteLine($"Number: {item.Number}, InPlace: {item.InPlace}");
}
// Time Complexity = O(n)
// Space Complexity = O(n)



#endregion

#region q5
int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
int[] numbersB = { 1, 3, 5, 7, 8 };

var resT5 = numbersA
            .SelectMany(collectionSelector: a => numbersB,
                        resultSelector: (a, b) => new { a, b })
                       .Where(x => x.a < x.b);
var queryT5 = from a in numbersA
              from b in numbersB
              where a < b
              select new { a, b };
foreach (var item in resT5)
{
    Console.WriteLine($"{item.a} is less than {item.b}");
}

// Time Complexity = O(m*n) where m and n are the lengths of numbersA and numbersB respectively.
// Space Complexity = O(m*n)
#endregion

#region q6
var resT6 = ListGenerator.OrderList
           .Where(o => o.Total < 500);
var queryT6 = from o in ListGenerator.OrderList
              where o.Total < 500
              select o;
// Time Complexity = O(n)
// Space Complexity = O(n)

#endregion

#region q7

var resT7 = ListGenerator.OrderList
            .Where(o => o.Date.Year >= 1998);
var queryT7 = from o in ListGenerator.OrderList
              where o.Date.Year >= 1998
              select o;
// Time Complexity = O(n)
// Space Complexity = O(n)


#endregion

#region q8
var resT8 = ListGenerator.ProductList
    .Select(p => new ProductSummary(p.Name, p.Category, p.UnitPrice));
var queryT8 = from p in ListGenerator.ProductList
              select new ProductSummary(p.Name, p.Category, p.UnitPrice);
// Time Complexity = O(n)
// Space Complexity = O(n)

#endregion

#region q9
var resT9 = ListGenerator.ProductList
            .Select(p => p.ToDto());
var queryT9 = from p in ListGenerator.ProductList
              select p.ToDto();
// Time Complexity = O(n)
// Space Complexity = O(n)

#endregion

#region q10
var resT10 = ListGenerator.ProductList
            .Select(p => ProductMapper.ToDto(p));
var queryT10 = from p in ListGenerator.ProductList
               select ProductMapper.ToDto(p);
// Time Complexity = O(n)
// Space Complexity = O(n)

#endregion

#region q11
/*


# ✅ **T11 — مقارنة بين استراتيجيات الـ Projection في LINQ**

عند التعامل مع البيانات في LINQ، يمكن تمثيل النتائج بأكثر من طريقة. كل طريقة لها مميزات وعيوب، ولها سيناريوهات مناسبة. هنا سنقارن بين أربع طرق أساسية:

1. Anonymous Types
2. Record Types
3. Instance-level mapping (ToDto() inside Product)
4. Static mapper class (ProductMapper)

المقارنة ستكون من حيث:
✅ Coupling
✅ Reusability
✅ Maintainability
✅ Readability
✅ Scenarios (متى يُفضل استخدامها)

---

# 1️⃣ ✅ **Anonymous Types**

```csharp
var res = products.Select(p => new { p.Name, p.Price });
```

## ✅ المميزات

* **أسرع طريقة** لعمل Projection.
* **لا تحتاج تعريف كلاس** أو كتابة DTO.
* **مثالية للاستعلامات السريعة داخل LINQ.**
* **خفيفة جدًا** ولا تسبب أي تكلفة إنشاء types.

## ❌ العيوب

* **لا يمكن إرجاعها من ميثود** → لأنها ليست نوعًا مُسمّى.
* **غير قابلة لإعادة الاستخدام** → كل مكان يحتاج projection جديد.
* **لا تناسب المشاريع الكبيرة** أو APIs.
* **تزيد من تكرار الكود** إذا استخدمت كثيرًا.

## 🎯 **متى تستخدمها؟**

* عند بناء استعلام سريع داخل LINQ.
* عند عمل grouping أو projection مؤقت.
* عند التعامل مع بيانات intermediate أثناء العمل.

---

# 2️⃣ ✅ **Record Types (DTOs)**

```csharp
public record ProductDTO(string Name, string Category, decimal Price);
```

## ✅ المميزات

* **immutable** → آمنة جدًا للقراءة.
* **أكثر تنظيمًا من anonymous types**.
* **مناسبة للـ APIs و الـ Services**.
* **قابلة لإعادة الاستخدام** في المشروع.
* **واضحة جدًا أثناء القراءة**.

## ❌ العيوب

* تحتاج لكتابة تعريف record جديد لكل DTO.
* قد تُسبب زيادة عدد الملفات في المشروع.
* ما تزال الـ mapping logic خارج الـ Product نفسه.

## 🎯 **متى تستخدمها؟**

* في الـ REST APIs.
* عند نقل البيانات بين طبقات المشروع (Services → Controllers).
* في المشاريع المتوسطة والكبيرة.

---

# 3️⃣ ✅ **Instance-level ToDto() Method**

```csharp
public ProductDTO ToDto()
{
    return new ProductDTO(Name, Category, UnitPrice);
}
```

## ✅ المميزات

* **نقل منطق التحويل داخل الكلاس نفسه**.
* يمنع تكرار كود الـ projection خارج المنتج.
* **Readability ممتازة** عند استخدامه داخل LINQ:

  ```csharp
  .Select(p => p.ToDto())
  ```
* مناسب عندما المنتج يعرف كيف يقدّم “نسخة لنقل البيانات”.

## ❌ العيوب

* **يزيد Coupling** بين Product و ProductDTO:

  * Product يعرف DTO.
* غير مناسب إذا كانت DTOs تنتمي لطبقة مختلفة (مثل API layer).
* قد يعتبره البعض اختراقًا لمبدأ **Single Responsibility**.

## 🎯 **متى تستخدمها؟**

* عندما يكون المشروع بسيط أو متوسط.
* عندما يكون DTO بسيط وغير تابع لطبقة أخرى.
* عندما تريد اختصار الأكواد داخل الـ LINQ.

---

# 4️⃣ ✅ **Static Mapper Class (ProductMapper)**

```csharp
ProductMapper.ToDto(p);
```

## ✅ المميزات

* **أقل Coupling** لأن Product لا يعرف أي شيء عن DTO.
* mapper مستقل → يسهل تعديله دون التأثير على Product.
* **قابل لإعادة الاستخدام** في أي مكان داخل المشروع.
* أفضل اختيار في المشاريع الكبيرة والـ layered architecture.
* يمكن توسيعه ليصبح جزء من:

  * AutoMapper
  * Mapster
  * Clean Architecture mapping

## ❌ العيوب

* يتطلب كتابة كود أكثر من ToDto().
* تحتاج تستدعي Mapper كل مرة:

  ```csharp
  .Select(p => ProductMapper.ToDto(p))
  ```

## 🎯 **متى تستخدمها؟**

* في المشاريع الكبيرة.
* في الـ Clean Architecture.
* في التطبيقات التي تعتمد على طبقات متعددة (DAL → BLL → API).
* عند الحاجة لمابّينج موحد وقابل للصيانة بمرور الوقت.

---

# ✅ **الخلاصة**

كل طريقة لها مكانها المناسب:

* **Anonymous Types** → الأفضل للاستعلامات المؤقتة والسريعة.
* **Record Types (DTO)** → الأفضل لنقل البيانات وتنظيمها في مشاريع متوسط/كبيرة.
* **Instance-level ToDto()** → الأفضل للبساطة، لكنه يربط المنتج بالـ DTO.
* **Static Mapper** → الأفضل هندسيًا للمشاريع الكبيرة والطبقات المتعددة.

في النهاية… الاختيار الصحيح يعتمد على:

✅ حجم المشروع
✅ نوع المعمارية
✅ احتياجات الـ mapping
✅ مقدار التوسع المطلوب في المستقبل

---


  */
#endregion

#region q12
var resT12 = ListGenerator.ProductList
           .OrderBy(p => p.Category)
           .ThenByDescending(p => p.UnitPrice)
           .Select(p => new ProductSummary(p.Name, p.Category, p.UnitPrice));

var queryT12 = from p in ListGenerator.ProductList
               orderby p.Category, p.UnitPrice descending
               select new ProductSummary(p.Name, p.Category, p.UnitPrice);
// Time Complexity = O(n log n) لان في SORTING
// Space Complexity = O(n)
#endregion

#region q13

var filtered = ListGenerator.ProductList
    .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 10);
var totalStockValue = filtered
    .Sum(p => p.UnitPrice * p.UnitsInStock);

var resT13 = ListGenerator.ProductList
    .OrderByDescending(p => p.UnitPrice)
    .ThenBy(p => p.Name)
    .Select(p => new
    {
        p.Name,
        p.Category,
        p.UnitPrice,
        p.UnitsInStock,
        TotalStockValue = totalStockValue,

    });

var filteredQ =
    from p in ListGenerator.ProductList
    where p.UnitsInStock > 0 && p.UnitPrice > 10
    select p;

var totalStockValueQ =
    filteredQ.Sum(p => p.UnitPrice * p.UnitsInStock);

var queryT13 =
    from p in filteredQ
    orderby p.UnitPrice descending, p.Name
    select new
    {
        p.Name,
        p.Category,
        p.UnitPrice,
        p.UnitsInStock,
        TotalStockValue = totalStockValueQ
    };

// Time Complexity = O(n log n)
// Space Complexity = O(n)
#endregion

#region q14
List<long> selectedIds = [1, 2, 3, 4, 5];

var resT14 = ListGenerator.ProductList
    .Where(p => selectedIds.Contains(p.Id))
    .OrderBy(p => p.Category)
    .ThenBy(p => p.Name)
    .Select(p => new
    {
        p.Id,
        p.Name,
        p.Category,
        p.UnitPrice,

    });

var queryT14 = from p in ListGenerator.ProductList
               where selectedIds.Contains(p.Id)
               orderby p.Category, p.Name
               select new
               {
                   p.Id,
                   p.Name,
                   p.Category,
                   p.UnitPrice,
               };
// Time Complexity = O(n log n)
// Space Complexity = O(n)




#endregion

#endregion

#region Element Operators
#region q1
var resE1 = ListGenerator.ProductList
    .FirstOrDefault(p => p.UnitsInStock < 1);

var queryE1 =
    (from p in ListGenerator.ProductList
     where p.UnitsInStock < 1
     select p)
    .FirstOrDefault();
/*
SELECT TOP(1) *
FROM Products
WHERE UnitsInStock < 1;

 * */
// Time Complexity = O(n)
// Space Complexity = O(1)
#endregion

#region q2
var resE2 = ListGenerator.ProductList
           .FirstOrDefault(p => p.UnitPrice > 1000);

var queryE2 = (from p in ListGenerator.ProductList
               where p.UnitPrice > 1000
               select p).FirstOrDefault();
/*
 * select top(1) *
 * from Products
 * where UnitPrice > 1000;
 * */

// Time Complexity = O(n)
// Space Complexity = O(1)
#endregion

#region q3
int[] Arr7 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var resE3 = Arr7
           .Where(value => value > 5)
           .ElementAtOrDefault(1);
var queryE3 = (from p in Arr7
               where p > 5
               select p).ElementAtOrDefault(1);

// Time Complexity = O(n)
//Space Complexity = O(1)
#endregion

#region q4
/*
---

# ✅ **E4 – Explain the Generated SQL When Using FirstOrDefault vs SingleOrDefault**

# ✅ **& When to Use Each One**

---

# ✅ **1) ماذا يحدث في SQL عند استخدام FirstOrDefault؟**

عندما تستخدم:

```csharp
.FirstOrDefault(p => p.Price > 1000)
```

يقوم EF Core بترجمة هذا إلى SQL يحتوي على:

### ✅ **TOP (1)**

### ✅ لأنه يريد أول صف فقط

### ✅ بدون التحقق من عدد الصفوف الأخرى

## ✅ **SQL Generated:**

```sql
SELECT TOP(1) *
FROM Products
WHERE Price > 1000;
```

### ✅ ملاحظات:

*SQL يأخذ** أول صف فقط**
* لا يتحقق هل يوجد صفوف أخرى
* لا يرمي Error لو يوجد مليون صف
* أسرع في التنفيذ لأنه يوقف القراءة عند أول نتيجة

---

# ✅ **2) ماذا يحدث في SQL عند استخدام SingleOrDefault؟**

عندما تستخدم:

```csharp
.SingleOrDefault(p => p.Price > 1000)
```

يجب أن يكون:

✅ إمّا** عنصر واحد فقط**
✅ أو **null**
❌ لو يوجد أكثر من عنصر → Exception في C#

### ⚠️ **SQL لا يستطيع التحقق من وجود عنصر واحد فقط**

لذلك EF Core يعمل الآتي:

### ✅ يجلب كل العناصر المطابقة

ثم C# يتحقق بعد ذلك.

## ✅ **SQL Generated:**

```sql
SELECT *
FROM Products
WHERE Price > 1000;
```

### ✅ EF Core يحصل على *كل* النتائج

ثم يفحص عددها في الذاكرة:

*لو * *0 نتائج * * → يرجع null
* لو **1 نتيجة** → يرجعها
* لو **>1 نتيجة** → يرمي Exception

---


# ✅ **4) متى نستخدم FirstOrDefault؟**

✅ عندما:

*يوجد احتمال كبير أن تظهر **عدة نتائج**
* لا يهمك سوى **أول نتيجة فقط**
* تريد قراءة أسرع
* لا تحتاج فرض uniqueness
* تريد التعامل بأمان بدون Exceptions

### ✔ مثال:

* أول منتج سعره > 1000
* أول طالب حصل على درجة A
* أول Order في اليوم

---

# ✅ **5) متى نستخدم SingleOrDefault؟**

✅ عندما تتوقع:

***عنصر واحد فقط**
* أو ممكن لا يوجد عناصر أبدًا (في هذه الحالة يرجع null)

❌ لكن لو وجد عنصرين → يرمي Exception

### ✔ أمثلة حقيقية:

* البحث عن User بالـ Email (لأنه فريد)
* البحث بـ Primary Key
* Product.Id
* البحث عن رقم بطاقة أو رقم قومي

### ✅ لماذا؟

لأنك تتوقع:

*إما * *عنصر واحد**
* أو **لا شيء**

---

# ✅ **6) الأداء (Performance)**

### ✅ FirstOrDefault

* أسرع
* يقرأ أول نتيجة فقط
* لا يجلب كل البيانات

### ✅ SingleOrDefault

* أبطأ
* يجلب **كل** الصفوف المطابقة
* يتحقق منها في الذاكرة
* يستهلك وقت وذاكرة أكثر

---

# ✅ **7) أمثلة سلوكية (Behavior)**

### لو النتائج هكذا:

```
{ 12, 15, 20 }
```

#### ✅ FirstOrDefault

→ يرجع 12
ولا يهتم بالعدد

#### ✅ SingleOrDefault

→ يرمي Exception:
“Sequence contains more than one matching element”

#### ✅ لو لا يوجد نتائج

الاثنان يرجعان null ✅

---

# ✅ **الخلاصة الذهبية**

| استخدم              | متى؟                                                       |
| ------------------- | ---------------------------------------------------------- |
| **FirstOrDefault**  | عندما تريد أول عنصر، ولا يهمك عدد العناصر. أسرع.           |
| **SingleOrDefault** | عندما تريد التأكد من أن هناك عنصر واحد فقط، وإلا فهذا خطأ. |

---
*/

#endregion
#endregion
#region Aggregate Operators
#region q1
int[] Arr8 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var resA1 = Arr8
           .Count(value => value % 2 != 0);
var queryA1 = (from p in Arr8
               where p % 2 != 0
               select p).Count();

// Time Complexity = O(n)
// Space Complexity = O(1)

#endregion

#region q2
var resA2 = ListGenerator.CustomerList
           .Select(c => new
           {
               c.Name,
               NumberofOrders = c.Orders?.Count() ?? 0
           });
var queryA2 = from c in ListGenerator.CustomerList
              select new
              {
                  c.Name,
                  NumberofOrders = c.Orders?.Count() ?? 0
              };
//Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q3
var resA3 = ListGenerator.ProductList
            .GroupBy(p => p.Category)
            .Select(p => new
            {
                Category = p.Key,
                NumberOfProducts = p.Count()

            });

var queryA3 = from p in ListGenerator.ProductList
              group p by p.Category into c
              select new
              {
                  Category = c.Key,
                  NumberOfProducts = c.Count()
              };

/*
 * select 
 *    Category
 *    count(*) as NumberOfProducts
 * from Products
 * GROUP BY Category;
 */

// Time Complexity = O(n)
// Space Complexity = O(n)


#endregion

#region q4
int[] Arr9 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

var resA4 = Arr9
    .Sum(n => n);

var queryA4 = (from n in Arr9
               select n).Sum();

// Time Complexity = O(n)
// Space Complexity = O(1)
#endregion

#region q5
string[] words1 = File.ReadAllLines("dictionary_english.txt");
var resA5 = words
    .Select(w => w.Length)
    .Sum();

var queryA5 =
    (from w in words
     select w.Length).Sum();

// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q6
string[] words2 = File.ReadAllLines("dictionary_english.txt");

var resA6 = words2
     .Select(w => w.Length)
     .Min();

var queryA6 = (from w in words2
               select w.Length).Min();
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q7
string[] words3 = File.ReadAllLines("dictionary_english.txt");

var resA7 = words3
     .Select(w => w.Length)
     .Max();

var queryA7 = (from w in words3
               select w.Length).Max();
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q8
var resA8 = words3
     .Select(w => w.Length)
     .Average();

var queryA8 = (from w in words3
               select w.Length).Average();
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q9
var resA9 = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
    });


var queryA9 =
    from p in ListGenerator.ProductList
    group p by p.Category into g
    select new
    {
        Category = g.Key,
        TotalUnitsInStock = g.Sum(x => x.UnitsInStock)
    };


/*
SELECT 
    Category,
    SUM(UnitsInStock) AS TotalUnitsInStock
FROM Products
GROUP BY Category;

 */

// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q10
var resA10 = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        CheapestPrice = g.Min(p => p.UnitPrice)
    });


var queryA10 =
    from p in ListGenerator.ProductList
    group p by p.Category into g
    select new
    {
        Category = g.Key,
        CheapestPrice = g.Min(x => x.UnitPrice)
    };


/*
SELECT 
    Category,
    Min(UnitPrice) AS CheapestPrice
FROM Products
GROUP BY Category;

 */

// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q11
var resA11 = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .SelectMany(g => 
    {
        var cheapestPrice = g.Min(x => x.UnitPrice);
        return g.Where(p => p.UnitPrice == cheapestPrice).ToList();
    });
    

    
var queryA11 = from p in ListGenerator.ProductList
               group p by p.Category into g
               let cheapestPrice = g.Min(x=> x.UnitPrice)
               from i in g
               where i.UnitPrice == cheapestPrice
               select i;
foreach (var item in queryA11)
{
    Console.WriteLine(item);
}
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q12
var resA12 = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        MostExpensivePrice = g.Max(p => p.UnitPrice)
    });


var queryA12 =
    from p in ListGenerator.ProductList
    group p by p.Category into g
    select new
    {
        Category = g.Key,
        MostExpensivePrice = g.Max(x => x.UnitPrice)
    };


/*
SELECT 
    Category,
    Max(UnitPrice) AS MostExpensivePrice
FROM Products
GROUP BY Category;

 */

// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q13
var resA13 = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .SelectMany(g =>
    {
        var maxPrice = g.Min(x => x.UnitPrice);
        return g.Where(p => p.UnitPrice == maxPrice);
    });
var queryA13 = from p in ListGenerator.ProductList
               group p by p.Category into g
               let MaxPrice = g.Max(x => x.UnitPrice)
               from i in g
               where i.UnitPrice == MaxPrice
               select i;
// Time Complexity = O(n)
// Space Complexity = O(n)
#endregion

#region q14
var resA14 = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        g.Key,
        AvgPrice = g.Average(x => x.UnitPrice)
    });
var queryA14 = from p in ListGenerator.ProductList
               group p by p.Category into g

               select new
               {
                   g.Key,
                   AvgPrice = g.Average(x => x.UnitPrice)
               };
/*
 * SELECT 
    Category,
    AVG(UnitPrice) AS AvgPrice
FROM Products
GROUP BY Category;
*/

//Time Complexity = O(n)
//Space Complexity = O(n)

#endregion
public record ProductSummary(string Name, string Category, decimal Price);
public record ProductDTO(string Name, string Category, decimal Price);

public static class ProductMapper
{
    public static ProductDTO ToDto(Product p)
    {
        return new ProductDTO(p.Name, p.Category, p.UnitPrice);
    }
}

