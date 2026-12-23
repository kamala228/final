// Настраиваем кодировку UTF-8 для корректного отображения и ввода кириллицы в консоли
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// Двумерный массив с информацией о товарах: [индекс, 0] — название, [индекс, 1] — категория
string[,] productInfo =
{
    { "Телефон", "Електроніка" },
    { "Навушники", "Аудіо" },
    { "Клавіатура", "Периферія" },
    { "Миша", "Периферія" },
    { "Монітор", "Електроніка" },
    { "Ноутбук", "Електроніка" },
    { "Колонка", "Аудіо" },
    { "Вебкамера", "Периферія" },
    { "Флешка", "Носії" },
    { "Жорсткий диск", "Носії" }
};

// Параллельные массивы цен и остатков на складе (индексы соответствуют строкам productInfo)
decimal[] prices = [15000, 1200, 2500, 900, 8500, 32000, 1800, 1400, 350, 2700];
int[] quantities = [5, 10, 7, 15, 4, 3, 8, 6, 25, 9];

// Корзина хранится в двух списках: индексы товаров и выбранное количество каждого товара
List<int> cartProductIds = [];
List<int> cartQuantities = [];

// История оформленных заказов и общая сумма всех продаж для статистики
List<string> orderHistory = [];
decimal totalSales = 0;

// Словарь «категория -> количество товаров», чтобы быстро показывать статистику по категориям
Dictionary<string, int> categories = BuildCategoriesDictionary();

// Главный цикл программы: показываем меню, пока пользователь не выберет выход (0)
bool isRunning = true;
while (isRunning)
{
    Console.WriteLine("\n===== МАГАЗИН =====");
    Console.WriteLine("1. Переглянути товари");
    Console.WriteLine("2. Пошук товару");
    Console.WriteLine("3. Додати товар до кошика");
    Console.WriteLine("4. Переглянути кошик");
    Console.WriteLine("5. Видалити товар із кошика");
    Console.WriteLine("6. Оформити замовлення");
    Console.WriteLine("7. Статистика магазину");
    Console.WriteLine("0. Вихід");
    Console.Write("Оберіть дію: ");

    // Читаем выбор пользователя, защищаясь от null и лишних пробелов
    string choice = (Console.ReadLine() ?? "").Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            ShowProducts();
            break;
        case "2":
            SearchProducts();
            break;
        case "3":
            AddToCart();
            break;
        case "4":
            ShowCart();
            break;
        case "5":
            RemoveFromCart();
            break;
        case "6":
            Checkout();
            break;
        case "7":
            ShowStatisticsMenu();
            break;
        case "0":
            isRunning = false;
            Console.WriteLine("Дякуємо за візит!");
            break;
        default:
            Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
            break;
    }
}

// Подсчитывает количество товаров в каждой категории на основе массива productInfo
Dictionary<string, int> BuildCategoriesDictionary()
{
    Dictionary<string, int> result = new();
    for (int i = 0; i < productInfo.GetLength(0); i++)
    {
        string category = productInfo[i, 1];
        if (result.ContainsKey(category))
        {
            result[category]++;
        }
        else
        {
            result.Add(category, 1);
        }
    }
    return result;
}

// Выводит таблицу всех товаров с их ID, названием, ценой, остатком и категорией
void ShowProducts()
{
    Console.WriteLine($"{"ID",-4} | {"Назва",-15} | {"Ціна",-8} | {"Кількість",-10} | {"Категорія",-12}");
    Console.WriteLine(new string('-', 62));

    for (int i = 0; i < productInfo.GetLength(0); i++)
    {
        // ID выводим с 1 (i + 1), чтобы пользователю было удобнее, чем нумерация с 0
        Console.WriteLine($"{i + 1,-4} | {productInfo[i, 0],-15} | {prices[i],-8} | {quantities[i],-10} | {productInfo[i, 1],-12}");
    }
}

// Ищет товары по части названия без учёта регистра
void SearchProducts()
{
    Console.Write("Введіть назву товару для пошуку: ");
    string query = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrEmpty(query))
    {
        Console.WriteLine("Пошуковий запит не може бути порожнім.");
        return;
    }

    bool found = false;

    for (int i = 0; i < productInfo.GetLength(0); i++)
    {
        if (productInfo[i, 0].Contains(query, StringComparison.OrdinalIgnoreCase))
        {
            // Заголовок таблицы печатаем один раз — только если нашёлся хотя бы один товар
            if (!found)
            {
                Console.WriteLine($"{"ID",-4} | {"Назва",-15} | {"Ціна",-8} | {"Кількість",-10} | {"Категорія",-12}");
                Console.WriteLine(new string('-', 62));
                found = true;
            }

            Console.WriteLine($"{i + 1,-4} | {productInfo[i, 0],-15} | {prices[i],-8} | {quantities[i],-10} | {productInfo[i, 1],-12}");
        }
    }

    if (!found)
    {
        Console.WriteLine("Товарів за вашим запитом не знайдено.");
    }
}

// Добавляет выбранный товар и его количество в корзину с проверкой остатков на складе
void AddToCart()
{
    ShowProducts();
    Console.Write("\nВведіть ID товару: ");
    if (!int.TryParse(Console.ReadLine(), out int id) || id < 1 || id > productInfo.GetLength(0))
    {
        Console.WriteLine("Невірний ID товару.");
        return;
    }

    // Переводим пользовательский ID (с 1) в индекс массива (с 0)
    int index = id - 1;
    if (quantities[index] == 0)
    {
        Console.WriteLine("Цього товару немає на складі.");
        return;
    }

    // Проверяем, есть ли этот товар уже в корзине, чтобы не дать добавить больше, чем есть на складе
    int inCart = 0;
    int cartIndex = cartProductIds.IndexOf(index);
    if (cartIndex != -1)
    {
        inCart = cartQuantities[cartIndex];
    }

    int available = quantities[index] - inCart;
    if (available <= 0)
    {
        Console.WriteLine("Увесь доступний залишок цього товару вже у кошику.");
        return;
    }

    Console.Write($"Введіть кількість (доступно {available}): ");
    if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
    {
        Console.WriteLine("Кількість має бути додатним числом.");
        return;
    }

    if (qty > available)
    {
        Console.WriteLine($"Недостатньо товару на складі. Можна додати максимум {available} шт.");
        return;
    }

    // Если товар уже в корзине — увеличиваем его количество, иначе добавляем новую позицию
    if (cartIndex != -1)
    {
        cartQuantities[cartIndex] += qty;
    }
    else
    {
        cartProductIds.Add(index);
        cartQuantities.Add(qty);
    }

    Console.WriteLine($"Товар \"{productInfo[index, 0]}\" ({qty} шт.) додано до кошика.");
}

// Показывает содержимое корзины и общую стоимость выбранных товаров
void ShowCart()
{
    if (cartProductIds.Count == 0)
    {
        Console.WriteLine("Кошик порожній.");
        return;
    }

    decimal total = 0;
    Console.WriteLine($"{"№",-4} | {"Назва",-15} | {"Ціна",-8} | {"Кількість",-10} | {"Сума",-10}");
    Console.WriteLine(new string('-', 60));

    for (int i = 0; i < cartProductIds.Count; i++)
    {
        int prodIndex = cartProductIds[i];
        int qty = cartQuantities[i];
        decimal sum = prices[prodIndex] * qty;
        total += sum;

        Console.WriteLine($"{i + 1,-4} | {productInfo[prodIndex, 0],-15} | {prices[prodIndex],-8} | {qty,-10} | {sum,-10}");
    }

    Console.WriteLine(new string('-', 60));
    Console.WriteLine($"Загальна вартість: {total} грн");
}

// Удаляет выбранную позицию из корзины по её порядковому номеру
void RemoveFromCart()
{
    if (cartProductIds.Count == 0)
    {
        Console.WriteLine("Кошик порожній.");
        return;
    }

    ShowCart();
    Console.Write("\nВведіть номер позиції у кошику для видалення: ");
    if (!int.TryParse(Console.ReadLine(), out int pos) || pos < 1 || pos > cartProductIds.Count)
    {
        Console.WriteLine("Невірний номер позиції.");
        return;
    }

    // Удаляем элемент синхронно из обоих списков корзины
    int removedProductIndex = cartProductIds[pos - 1];
    cartProductIds.RemoveAt(pos - 1);
    cartQuantities.RemoveAt(pos - 1);

    Console.WriteLine($"Товар \"{productInfo[removedProductIndex, 0]}\" видалено з кошика.");
}

// Оформляет заказ: печатает чек, списывает товары со склада, сохраняет заказ в историю и очищает корзину
void Checkout()
{
    if (cartProductIds.Count == 0)
    {
        Console.WriteLine("Кошик порожній. Немає чого оформлювати.");
        return;
    }

    decimal orderTotal = 0;
    List<string> orderItems = [];

    Console.WriteLine("===== ЧЕК ЗАМОВЛЕННЯ =====");
    for (int i = 0; i < cartProductIds.Count; i++)
    {
        int prodIndex = cartProductIds[i];
        int qty = cartQuantities[i];
        decimal sum = prices[prodIndex] * qty;
        orderTotal += sum;

        // Уменьшаем остаток товара на складе
        quantities[prodIndex] -= qty;
        string itemLine = $"{productInfo[prodIndex, 0]} x{qty} = {sum} грн";
        orderItems.Add(itemLine);
        Console.WriteLine(itemLine);
    }

    Console.WriteLine($"Разом до сплати: {orderTotal} грн");

    // Обновляем общую статистику продаж и записываем заказ в историю
    totalSales += orderTotal;
    orderHistory.Add($"Замовлення #{orderHistory.Count + 1}: {string.Join(", ", orderItems)} | Сума: {orderTotal} грн");

    // Очищаем корзину после успешного оформления
    cartProductIds.Clear();
    cartQuantities.Clear();

    Console.WriteLine("Замовлення успішно оформлено!");
}

// Подменю для просмотра разных разделов статистики магазина
void ShowStatisticsMenu()
{
    bool inStats = true;
    while (inStats)
    {
        Console.WriteLine("\n===== СТАТИСТИКА МАГАЗИНУ =====");
        Console.WriteLine("1. Загальна статистика");
        Console.WriteLine("2. Категорії товарів");
        Console.WriteLine("3. Історія замовлень");
        Console.WriteLine("0. Повернутися до головного меню");
        Console.Write("Оберіть дію: ");

        string choice = (Console.ReadLine() ?? "").Trim();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                ShowGeneralStatistics();
                break;
            case "2":
                ShowCategories();
                break;
            case "3":
                ShowOrderHistory();
                break;
            case "0":
                inStats = false;
                break;
            default:
                Console.WriteLine("Невірний вибір.");
                break;
        }
    }
}

// Вычисляет и выводит общую статистику: остатки, продажи, самый дорогой/дешёвый товар и максимум на складе
void ShowGeneralStatistics()
{
    int totalStock = 0;
    int maxPriceIndex = 0;
    int minPriceIndex = 0;
    int maxStockIndex = 0;

    // За один проход по товарам собираем все нужные показатели
    for (int i = 0; i < productInfo.GetLength(0); i++)
    {
        totalStock += quantities[i];

        if (prices[i] > prices[maxPriceIndex])
        {
            maxPriceIndex = i;
        }

        if (prices[i] < prices[minPriceIndex])
        {
            minPriceIndex = i;
        }

        if (quantities[i] > quantities[maxStockIndex])
        {
            maxStockIndex = i;
        }
    }

    Console.WriteLine($"Загальна кількість товарів на складі: {totalStock} шт.");
    Console.WriteLine($"Загальна кількість оформлених замовлень: {orderHistory.Count}");
    Console.WriteLine($"Загальна сума продажів: {totalSales} грн");
    Console.WriteLine($"Найдорожчий товар: {productInfo[maxPriceIndex, 0]} ({prices[maxPriceIndex]} грн)");
    Console.WriteLine($"Найдешевший товар: {productInfo[minPriceIndex, 0]} ({prices[minPriceIndex]} грн)");
    Console.WriteLine($"Товар із найбільшою кількістю на складі: {productInfo[maxStockIndex, 0]} ({quantities[maxStockIndex]} шт.)");
}

// Выводит список всех категорий и количество товаров в каждой из них
void ShowCategories()
{
    Console.WriteLine("Категорії товарів:");
    foreach (KeyValuePair<string, int> category in categories)
    {
        Console.WriteLine($"- {category.Key}: {category.Value} товарів");
    }
}

// Выводит историю всех оформленных за сессию заказов
void ShowOrderHistory()
{
    if (orderHistory.Count == 0)
    {
        Console.WriteLine("Історія замовлень порожня.");
        return;
    }

    foreach (string order in orderHistory)
    {
        Console.WriteLine(order);
    }
}