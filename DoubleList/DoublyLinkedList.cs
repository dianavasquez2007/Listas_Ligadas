using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoubleList;

public class DoublyLinkedList<T>
{
    private DoubleNodo<T>? _head;
    private DoubleNodo<T>? _tail;
    
    public DoublyLinkedList()
    {
        _tail = null;
        _head = null;
    }

    public void InsertAtBeginning(T data)
    {
        var newNode = new DoubleNodo<T>(data);
        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
        }
    }

    public void InsertAtEnd(T data)
    {
        var newNode = new DoubleNodo<T>(data);
        if (_tail == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            newNode.Prev = _tail;
            _tail.Next = newNode;
            _tail = newNode;
        }

    }

    public void InsertOrdered(T data)
    {
        var newNode = new DoubleNodo<T>(data);
       
        if (_head == null)
        {
            _head = _tail = newNode;
            return;
        }

        if (Comparer<T>.Default.Compare(data, _head.Data) < 0)
        {
            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
            return;
        }

        var current = _head;
        while (current.Next != null && Comparer<T>.Default.Compare(data, current.Next.Data) > 0)
        {
            current = current.Next;
        }

        newNode.Next = current.Next;
        newNode.Prev = current;
        if (current.Next != null)
        {
            current.Next.Prev = newNode;
        }
            
        else
        {
            _tail = newNode;
        }
            

        current.Next = newNode;
    }


    public string GetForward()
    {
        var output = String.Empty;
        var current = _head;
        while (current != null)
        {
            output += $"{current.Data} <==> ";
            current = current.Next;
        }
        return output.Substring(0, output.Length -6);
    }

    public string GetBackward()
    {
        var output = String.Empty;
        var current = _tail;
        while (current != null)
        {
            output +=$"{current.Data} <==> ";
            current = current.Prev;
        }
        return output.Substring(0, output.Length - 6);
    }

    public void RemoveFirstOccurrence(T data)
    {
        var current = _head;
        while (current != null)
        {
            if (current.Data!.Equals(data))
            {
                if (current.Prev != null)
                {
                    current.Prev.Next = current.Next;
                }
                else 
                {
                    _head = current.Next;
                }                                            
                
                if (current.Next != null)
                {
                    current.Next.Prev = current.Prev;
                }
                else
                {
                    _tail = current.Prev;
                }
                   
                return;
            }
            current = current.Next;
        }

    }

    public void RemoveAllOccurrences(T data)
    {
        var current = _head;
        while (current != null)
        {
            if (current.Data!.Equals(data))
            {
                var toRemove = current;
                current = current.Next;

                if (toRemove.Prev != null)
                {
                    toRemove.Prev.Next = toRemove.Next;
                }
                else 
                {
                    _head = toRemove.Next;
                }                                            
                
                if (toRemove.Next != null)
                {
                    toRemove.Next.Prev = toRemove.Prev;
                }
                else
                {
                    _tail = toRemove.Prev;
                }
            }
            else
            {
                current = current.Next;
            }
        }
    }

    public bool Exists(T data)
    {
        var current = _head;
        while (current != null)
        {
            if (current.Data!.Equals(data))
            {
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public void SortDescending()
    {
        if (_head == null) return;
        var current = _head;
        while (current != null)
        {
            var index = current.Next;
            while (index != null)
            {
                if (Comparer<T>.Default.Compare(current.Data!, index.Data!) < 0)
                {
                    var temp = current.Data;
                    current.Data = index.Data;
                    index.Data = temp;
                }
                index = index.Next;
            }
            current = current.Next;
        }
    }

    public List<(T Valor, int Frecuencia)> GetModes()
    {
        var frecuencia = new Dictionary<T, int>();
        var current = _head;

        while (current != null)
        {
            if (current.Data != null)
            {
                if (frecuencia.ContainsKey(current.Data))
                    frecuencia[current.Data]++;
                else
                    frecuencia[current.Data] = 1;
            }
            current = current.Next;
        }

        if (frecuencia.Count == 0)
            return new List<(T, int)>();

        var matriz = frecuencia.Select(kv => (Valor: kv.Key, Frecuencia: kv.Value)).ToList();

        matriz = matriz.OrderByDescending(x => x.Frecuencia).ToList();

        int maxFrecuencia = matriz.First().Frecuencia;

        var modas = matriz.Where(x => x.Frecuencia == maxFrecuencia).ToList();

        return modas;
    }

    public string GetTextGraph()
    {
        var frequency = new Dictionary<T, int>();
        var current = _head;
        while (current != null)
        {
            if (frequency.ContainsKey(current.Data))
            frequency[current.Data]++;
            
                
            else
            frequency[current.Data] = 1;
             current = current.Next;
                
        }

        var sb = new StringBuilder();
        foreach (var kv in frequency)
        {
            sb.AppendLine($"{kv.Key} {new string('*', kv.Value)}");
        }
        return sb.ToString();
    }



}