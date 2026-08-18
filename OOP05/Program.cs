namespace OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What happens when you assign one object variable to another object variable?
            // it just copy the refernce (when modifing another variable  it effect)

            //------------------------------------------------------------------------

            //b) Does assigning one object to another create a new object? Explain.
            //no just coping the refernce

            //------------------------------------------------------------------------------

            //c) What is the difference between copying an object and copying its reference?
            // Copying an object creates a separate object
            // Copying a reference makes two variables refer to the same object

            #endregion
            #region Question2
            //a) What is a Shallow Copy?
            // creats a new object and copies all value type fields ,for refernce fields are copied both objects point to the same nested objects

            //---------------------------------------------------------------------

            //b) What is a Deep Copy?
            //creats a new object and recursively copies all nested objects

            //-----------------------------------------------------------------------

            //c) What happens to reference-type members when a Shallow Copy is created?
            //copy a refence for it 

            //---------------------------------------------------

            //d) What happens to reference-type members when a Deep Copy is created?
            //it create new object for it and hold the same data

            //---------------------------------------------------------------

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //A Deep Copy is safer when an object contains a mutable reference-type field (such as a List<T>, an array, or a custom class) and modifying the copy must not unintentionally alter the original object

            #endregion
            #region Question3
            //a) What is a static field, and how is it different from an instance field?
            //static field is shared for all instance ,instance field doesnt share about all instanse

            //--------------------------------------------------------------------------

            //b) What is a static method? Can a static method directly access instance members?
            // for static attribute,no

            //-----------------------------------------------------------

            //c) What is a static constructor, and when is it executed?
            //a constructor that intaillize  static attribute,it  execude before using a class

            //--------------------------------------------------------

            //d) What is a static class? Can you create an object from a static class?
            // a class for attribuets static and cant create an object from it


            #endregion
            #region Question4
            //a) What is an Extension Method?
            //add new method to existing types without modifing the original

            //----------------------------------------------

            //b) What keyword must be used in the first parameter of an extension method?
            // this

            //----------------------------------------------

            //c) Where must an extension method be declared?
            //in static class 

            // ----------------------------------------------

            //d) Can an extension method access private members of the class it extends?
            //no cant access,just public attribute

            #endregion

        }
    }
}
