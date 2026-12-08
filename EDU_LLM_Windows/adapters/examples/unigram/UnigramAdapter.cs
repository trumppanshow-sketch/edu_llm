// EDU LLM public protocol example. This independent CPU algorithm learns only token frequencies.
// Build: csc /nologo /target:exe /platform:x64 /optimize+ /debug- /r:System.Web.Extensions.dll UnigramAdapter.cs
using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

public sealed class TrainingRequest
{
    public string protocol { get; set; }
    public int vocab { get; set; }
    public int dim { get; set; }
    public int context { get; set; }
    public int width { get; set; }
    public int incoming { get; set; }
    public int steps { get; set; }
    public double learning_rate { get; set; }
    public float[] embedding { get; set; }
    public float[] output { get; set; }
    public float[] bias { get; set; }
    public int[] inputs { get; set; }
    public int[] targets { get; set; }
}

internal static class UnigramAdapter
{
    private const string Protocol = "edu-llm.compact.train.v1";
    private const int Limit = 64 * 1024 * 1024;

    private static string ReadRequest()
    {
        var bytes = new byte[81920];
        using (var input = Console.OpenStandardInput())
        using (var body = new MemoryStream())
        {
            int count;
            while ((count = input.Read(bytes, 0, bytes.Length)) > 0)
            {
                if (body.Length + count > Limit) throw new InvalidDataException("Request exceeds 64 MiB.");
                body.Write(bytes, 0, count);
            }
            return new UTF8Encoding(false, true).GetString(body.GetBuffer(), 0, (int)body.Length);
        }
    }

    private static void Validate(TrainingRequest r)
    {
        if (r == null || r.protocol != Protocol) throw new InvalidDataException("Unsupported protocol.");
        if (r.vocab < 1 || r.dim < 1 || r.context < 1 || r.width < r.context ||
            r.steps < 0 || r.learning_rate <= 0 || double.IsInfinity(r.learning_rate) || double.IsNaN(r.learning_rate))
            throw new InvalidDataException("Invalid training dimensions or optimizer settings.");
        if (r.targets == null || r.targets.Length == 0 || r.incoming < 0 || r.incoming > r.targets.Length ||
            r.inputs == null || r.inputs.Length != (long)r.targets.Length * r.width ||
            r.embedding == null || r.embedding.Length != (long)r.vocab * (r.context + 1L) * r.dim ||
            r.output == null || r.output.Length != (long)r.dim * r.vocab ||
            r.bias == null || r.bias.Length != r.vocab)
            throw new InvalidDataException("Invalid token or weight array length.");
        foreach (int token in r.inputs)
            if (token < 0 || token >= r.vocab) throw new InvalidDataException("Invalid input token.");
        foreach (int token in r.targets)
            if (token < 0 || token >= r.vocab) throw new InvalidDataException("Invalid target token.");
        foreach (float[] tensor in new[] { r.embedding, r.output, r.bias })
            foreach (float value in tensor)
                if (float.IsNaN(value) || float.IsInfinity(value)) throw new InvalidDataException("Nonfinite weight.");
    }

    // Populate softmax probabilities and measure the average cross-entropy of this demonstration model.
    private static float Measure(float[] bias, int[] counts, int total, double[] probabilities)
    {
        float largest = bias[0];
        foreach (float value in bias) largest = Math.Max(largest, value);
        double sum = 0, weightedDifference = 0;
        for (int token = 0; token < bias.Length; token++)
        {
            double difference = (double)largest - bias[token];
            probabilities[token] = Math.Exp(-difference);
            sum += probabilities[token];
            weightedDifference += counts[token] * difference;
        }
        for (int token = 0; token < bias.Length; token++) probabilities[token] /= sum;
        float loss = (float)(Math.Log(sum) + weightedDifference / total);
        if (float.IsInfinity(loss) || float.IsNaN(loss)) throw new InvalidDataException("Nonfinite training loss.");
        return loss;
    }

    private static float[] Train(TrainingRequest r)
    {
        var counts = new int[r.vocab];
        foreach (int target in r.targets) counts[target]++;
        var probabilities = new double[r.vocab];
        var trace = new float[checked(r.steps + 2)];
        trace[0] = Measure(r.bias, counts, r.targets.Length, probabilities);
        var random = new Random(19);
        int batch = Math.Min(32, r.targets.Length);
        var batchCounts = new int[r.vocab];
        for (int step = 0; step < r.steps; step++)
        {
            Array.Clear(batchCounts, 0, batchCounts.Length);
            for (int sample = 0; sample < batch; sample++)
            {
                int row = batch == r.targets.Length ? sample : random.Next(r.targets.Length);
                batchCounts[r.targets[row]]++;
            }
            for (int token = 0; token < r.vocab; token++)
            {
                double gradient = probabilities[token] - (double)batchCounts[token] / batch;
                r.bias[token] = (float)(r.bias[token] - r.learning_rate * gradient);
            }
            trace[step + 2] = Measure(r.bias, counts, r.targets.Length, probabilities);
        }
        trace[1] = r.steps == 0 ? trace[0] : trace[r.steps + 1];
        return trace;
    }

    public static int Main()
    {
        try
        {
            var json = new JavaScriptSerializer { MaxJsonLength = Limit };
            TrainingRequest r = json.Deserialize<TrainingRequest>(ReadRequest());
            Validate(r);
            float[] loss = Train(r);
            string reply = json.Serialize(new { protocol = Protocol, embedding = r.embedding,
                                                output = r.output, bias = r.bias, trace = loss });
            if (reply.Length > Limit) throw new InvalidDataException("Response exceeds 64 MiB.");
            Console.OutputEncoding = new UTF8Encoding(false);
            Console.Write(reply);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
    }
}
