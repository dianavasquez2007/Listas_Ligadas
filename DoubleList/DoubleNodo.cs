namespace DoubleList
{
    public class DoubleNodo<T>
    {
        public DoubleNodo(T data)
        {
            Data = data;
            Prev = null;
            Next = null;
        }

        public DoubleNodo<T>? Prev { get; set; }
        public T? Data { get; set; }
        public DoubleNodo<T>? Next { get; set; }
    }
}
