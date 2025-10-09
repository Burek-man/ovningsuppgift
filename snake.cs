/*
Stack<string> stack = new Stack<string>();
    stack.push("S");
    stack.push("N");
    stack.push("A");
    stack.push("K");
    stack.push("E");


foreach (string letter in stack)
{
    Console.WriteLine(letter);
}
*/



string input1 = "[()]{}{[()()]()}";
string input2 = "[(])";

Stack<char> stack = new Stack<char>();

foreach (char c in input1)
{
    if (c == '(' || c == '[' || c == '{')
    {
        stack.Push(c);
    }
    else
    {
        if (stack.Count == 0) { break; }
        char top = stack.Pop();
        if ((top == '(' && c == ')') ||
            (top == '[' && c == ']') ||
            (top == '{' && c == '}'))
        {
            
        }
    }

}






Stack<string> stack = new Stack<string>();


