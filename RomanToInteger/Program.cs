string s = Convert.ToString(Console.ReadLine());
var Roman = new Dictionary<char, int> {
    { 'I', 1 }, {'V', 5 }, {'X', 10 }, {'L', 50 }, {'C', 100 }, {'D', 500 }, {'M', 1000 }
};
int arab = 0;
for (int i = 0; i < s.Length; i++)
{
    if (i+1 < s.Length && Roman[s[i]] < Roman[s[i+1]])
    {
        arab -= Roman[s[i]];
    }
    else
    {
        arab += Roman[s[i]];
    }
}
Console.WriteLine(arab);
Console.ReadKey();
