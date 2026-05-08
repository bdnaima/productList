// Mini-Project: Product List - Level 1 & 2

List<string> products = new List<string>(); // Initiate new List

Console.WriteLine("Enter product names."); // Write product names
Console.WriteLine("Type 'exit' to finish."); // Prompt to exit

while (true) { // Endless loop to continuously prompt for product names until "exit" is typed.
    Console.Write("Product: ");

    string input = Console.ReadLine()?.Trim() ?? "exit"; // Since ReadLine() can return null. If null does exist, we use "exit" as a default value.

    if (input.ToLower() == "exit") {
        break;
    }

    products.Add(input); // Add product to the list
}

products.Sort(); // Sort the product list

Console.WriteLine("Sorted product list:"); // Display sorted product list
foreach (string product in products) { // Iterate through each product
    Console.WriteLine($"-  {product} "); // Display each product
}

