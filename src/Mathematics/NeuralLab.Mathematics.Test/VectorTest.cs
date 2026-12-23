namespace NeuralLab.Mathematics.Test;

public class VectorTest
{
    [Fact]
    public void Addition_Vectors_should_return_new_Vector_Valid()
    {
        var vectorOne = new Vector(3, 4, 5);
        var vectorTwo = new Vector(5, 2, 1);

        var result = vectorOne.Addition(vectorTwo);
        Assert.Equal(8,result.Get(0));
        Assert.Equal(6,result.Get(1));
        Assert.Equal(6,result.Get(2));
    }   
    [Fact]
    public void Sub_Vectors_should_return_new_Vector_Valid()
    {
        var vectorOne = new Vector(6, 4, 5);
        var vectorTwo = new Vector(5, 2, 1);

        var result = vectorOne.Sub(vectorTwo);
        Assert.Equal(1,result.Get(0));
        Assert.Equal(2,result.Get(1));
        Assert.Equal(4,result.Get(2));
    }
    
    [Fact]
    public void Mult_Vector_should_return_new_Vector_Valid()
    {
        var vectorOne = new Vector(3, 4, 5);

        var result = vectorOne.Mult(2);
        Assert.Equal(6,result.Get(0));
        Assert.Equal(8,result.Get(1));
        Assert.Equal(10,result.Get(2));
    }
    [Fact]
    public void DotScallar_Vectors_should_return_new_Vector_Valid()
    {
        var vectorOne = new Vector(3, 4, 5);
        var vectorTwo = new Vector(2, 2, 1);

        var result = vectorOne.DotScalar(vectorTwo);
        Assert.Equal(19,result);
    }
}