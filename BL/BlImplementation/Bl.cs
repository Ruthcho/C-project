

using BL.BlApi;

namespace BL.BlImplementation;

internal class Bl: IBl
{
    public IStudent Student => new StudentImplementation();
    public IQuestion Question => new QuestionImplementation();
    public ITest Test => new TestImplementation();
}
