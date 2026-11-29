using MoodCover.App.LaunchSettings;
using MoodCover.App.Render.Models;

namespace MoodCover.App.Render.ImageRender;

public class WeightedSelector
{
    private readonly double[] _weights;
    public WeightedSelector(IReadOnlyList<TransformationParams> functions)
    {
        _weights = new double[functions.Count];
        double totalWeight = 0;

        for (int i = 0; i < functions.Count; i++)
        {
            totalWeight += functions[i].Weight;
            _weights[i] = totalWeight;
        }
    }

    public int SelectTransformationIndex(Random random)
    {

        double selectedWeight = random.NextDouble() * _weights[^1];
        
        for (int i = 0; i < _weights.Length; i++)
        {
            if (selectedWeight < _weights[i])
            {
                return i;
            }
        }
        return _weights.Length - 1;
    }
}