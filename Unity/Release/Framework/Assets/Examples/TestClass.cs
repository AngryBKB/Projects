namespace Examples
{
    [System.Serializable]
    public class TestClass
    {
        public int a;
        public string s;
        public bool b;

        public override string ToString()
        {
            return $"{a} {b} {s}";
        }
    }
}