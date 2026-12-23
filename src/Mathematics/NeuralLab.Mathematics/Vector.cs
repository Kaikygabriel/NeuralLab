namespace NeuralLab.Mathematics;

public class Vector
{
    public Vector( params List<double> vector)
    {
        _values = [.. vector];
    }
    //
    // public Vector()
    // {
    //     _values = [];
    // }

    private readonly List<double> _values;

    public double Get(int index)
    {
        if (index > _values.Count - 1 || index < 0)
            throw new ArgumentOutOfRangeException("Index invalid!");
        
        return _values[index];
    }
    
    public int Dimension()
        => _values.Count;

    public Vector Addition(Vector vector)
    {
        var tall = _values.Count > vector._values.Count ? _values.Count : vector._values.Count;
        var newList = new double[tall];
        
        for(var element = 0; element <=tall -1; element++)
        {
            if (vector._values.Count < element)
                newList[element] = _values[element];
            else if (_values.Count < element)
                newList[element] = vector._values[element];
            else
                newList[element] = vector._values[element] + _values[element];
        }

        return new Vector(newList.ToList());
    }
    public Vector Sub(Vector vector)
    {
        var tall = _values.Count > vector._values.Count ? _values.Count : vector._values.Count;
        var newList = new double[tall];
        
        for(var element = 0; element <=tall -1; element++)
        {
            // if (vector._values.Count < element)
            //     newList[element] = -_values[element];
            // else if (_values.Count < element)
            //     newList[element] = - vector._values[element];
            // else
                newList[element] =  _values[element] - vector._values[element] ;
        }

        return new Vector(newList.ToList());
    }

    public Vector Mult(double value) => new([.. _values.Select(x => x * value)]);

    public double DotScalar(Vector vector)
    {
        var tall = _values.Count > vector._values.Count ? _values.Count : vector._values.Count;
        var newArr = new double[tall];

        for(var element = 0; element <=tall -1; element++)
        {
            if (vector._values.Count < element)
                newArr[element] = _values[element];
            else if (_values.Count < element)
                newArr[element] =  vector._values[element];
            else
                newArr[element] = vector._values[element] * _values[element];
        }

        return newArr.Sum();
    }
}