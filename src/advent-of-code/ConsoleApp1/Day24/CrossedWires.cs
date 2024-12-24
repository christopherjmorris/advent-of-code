using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DotNetGraph.Compilation;
using DotNetGraph.Core;
using DotNetGraph.Extensions;

namespace ConsoleApp1.Day24;

internal class CrossedWires
{
    public static async Task PartTwo()
    {
        var (wires, gates) = ParseGateInput(File.ReadAllLines(@"Day24\input-gates.txt"));

        var graph = new DotGraph().WithIdentifier("AoC").Directed();
        foreach (var inputNodeNumber in Enumerable.Range(0, 45))
        {
            graph.Add(new DotNode()
                .WithIdentifier($"x{inputNodeNumber:D2}")
                .WithShape(DotNodeShape.Ellipse)
                .WithLabel($"x{inputNodeNumber:D2}"));
            graph.Add(new DotNode()
                .WithIdentifier($"y{inputNodeNumber:D2}")
                .WithShape(DotNodeShape.Ellipse)
                .WithLabel($"y{inputNodeNumber:D2}"));
        }

        foreach (var outputNodeNumber in Enumerable.Range(0, 46))
        {
            graph.Add(new DotNode()
                .WithIdentifier($"z{outputNodeNumber:D2}out")
                .WithShape(DotNodeShape.Ellipse)
                .WithLabel($"z{outputNodeNumber:D2}"));
        }

        foreach (var gate in gates)
        {
            graph.Add(new DotNode()
                .WithIdentifier(gate.OutputWire.Name)
                .WithShape(DotNodeShape.Rectangle)
                .WithLabel(gate.GetType().Name));
        }

        foreach (var outputNodeNumber in Enumerable.Range(0, 46))
        {
            graph.Add(new DotEdge()
                .From($"z{outputNodeNumber:D2}")
                .To($"z{outputNodeNumber:D2}out"));
        }

        foreach (var gate in gates)
        {
            graph.Add(new DotEdge()
                .From(gate.InputAWire.Name)
                .To(gate.OutputWire.Name)
                .WithLabel(gate.InputAWire.Name));

            graph.Add(new DotEdge()
                .From(gate.InputBWire.Name)
                .To(gate.OutputWire.Name)
                .WithLabel(gate.InputBWire.Name));
        }



        AddHalfAdder(graph, "z00", "bwv");
        AddFullAdder(graph, "tcd", "wqt", "z01", "sgv", "hqq");
        AddFullAdder(graph, "frj", "wsq", "z02", "bkc", "ckv");
        AddFullAdder(graph, "bbh", "rdf", "z03", "tbq", "frv");
        AddFullAdder(graph, "qdb", "ttv", "z04", "vjj", "mmh");
        AddFullAdder(graph, "pqh", "sdn", "z05", "rkt", "kqk");
        AddFullAdder(graph, "brk", "phw", "z06", "pqp", "hjd");
        AddFullAdder(graph, "cbr", "pdq", "z07", "dvs", "ksd");
        AddFullAdder(graph, "nrk", "btn", "z08", "vwf", "gdm");
        AddFullAdder(graph, "jkm", "nhk", "z09", "ftf", "pvb");
        AddFullAdder(graph, "njs", "thp", "z10", "fjh", "ncw");
        AddFullAdder(graph, "qff", "qnw", "z11", "stw", "wsv"); // qff/qnw gates swapped!
        AddFullAdder(graph, "mgj", "dcm", "z12", "hbq", "fbm");
        AddFullAdder(graph, "hnt", "msq", "z13", "pjj", "vmp");
        AddFullAdder(graph, "qwb", "dtc", "z14", "ggg", "kqc");
        AddFullAdder(graph, "pbk", "qsh", "z15", "wfw", "qcr");
        AddFullAdder(graph, "dfn", "z16", "pbv", "mvp", "dbj"); // z16/pvb
        AddFullAdder(graph, "bgt", "tfq", "z17", "svg", "rsq");
        AddFullAdder(graph, "nts", "bfd", "z18", "brq", "vrh");
        AddFullAdder(graph, "whj", "vmc", "z19", "qpj", "bkv");
        AddFullAdder(graph, "gcf", "scg", "z20", "gkj", "grv");






        await using var writer = new StringWriter();
        var context = new CompilationContext(writer, new CompilationOptions());
        await graph.CompileAsync(context);

        var result = writer.GetStringBuilder().ToString();

        // Save it to a file
        await File.WriteAllTextAsync(@"Day24\part2-graph.dot", result);
        Console.WriteLine("Generated");
    }

    private static void AddFullAdder(DotGraph graph, string inputsXorNode, string inputsAndNode, string carryXorNode, string carryAndNode, string orNode)
    {
        var xorNodeInputs = graph.GetNodeByIdentifier(inputsXorNode);
        var andNodeInputs = graph.GetNodeByIdentifier(inputsAndNode);
        var xorNodeCarry = graph.GetNodeByIdentifier(carryXorNode);
        var andNodeCarry = graph.GetNodeByIdentifier(carryAndNode);
        var orDotNode = graph.GetNodeByIdentifier(orNode);

        var fullAdder = new DotSubgraph()
            .WithIdentifier($"cluster-{Guid.NewGuid()}")
            .WithStyle(DotSubgraphStyle.Dashed);
        fullAdder
            .Add(xorNodeInputs)
            .Add(andNodeInputs)
            .Add(xorNodeCarry)
            .Add(andNodeCarry)
            .Add(orDotNode)
            .Add(CreateHalfAdder(xorNodeInputs, andNodeInputs))
            .Add(CreateHalfAdder(xorNodeCarry, andNodeCarry));
        graph.Add(fullAdder);
    }

    private static void AddHalfAdder(DotGraph graph, string xorNode, string andNode)
    {
        graph.Add(CreateHalfAdder(graph.GetNodeByIdentifier(xorNode), graph.GetNodeByIdentifier(andNode)));
    }

    private static DotSubgraph CreateHalfAdder(DotNode xorNode, DotNode andNode)
    {
        var subgraph = new DotSubgraph()
            .WithIdentifier($"cluster-{Guid.NewGuid()}")
            .WithStyle(DotSubgraphStyle.Dotted);
        subgraph.Add(xorNode);
        subgraph.Add(andNode);
        //graph.Add(subgraph);
        return subgraph;
    }

    public static void PartOne()
    {
        var (wires, gates) = ParseGateInput(File.ReadAllLines(@"Day24\input-gates.txt"));

        var inputSetterX = new InputSetter(GetNumberedWires(wires, "x", 45));
        var inputSetterY = new InputSetter(GetNumberedWires(wires, "y", 45));
        var collector = new OutputCollector(GetNumberedWires(wires, "z", 46));

        var inputX = 0b1_0011_0011_0111_0011_0101_0100_1101_0111_1110_1100_1101L;
        var inputY = 0b1_1001_1100_1101_1011_1000_1100_0100_1100_1000_0001_1001L;

        inputSetterX.SetInput(inputX);
        inputSetterY.SetInput(inputY);

        if (collector.IsOutputComplete(out var output))
        {
            Console.WriteLine($"Output: {output}  ( {output:b45} )");
        }
        else
        {
            Console.WriteLine("Output was not complete");
        }
    }

    private static Wire[] GetNumberedWires(Dictionary<string, Wire> wires, string letterPrefix, int count)
    {
        return Enumerable.Range(0, count)
            .Select(n => $"{letterPrefix}{n:d2}")
            .Select(wireName => wires[wireName])
            .ToArray();
    }

    public static (Dictionary<string, Wire> wires, List<Gate> gates) ParseGateInput(IEnumerable<string> gateInputs)
    {
        var wires = new Dictionary<string, Wire>();
        var gates = new List<Gate>();

        var gateInputRegex = new Regex(@"(?<wireA>[a-z0-9]*) (?<gate>[A-Z]*) (?<wireB>[a-z0-9]*) -> (?<wireOut>[a-z0-9]*)");
        foreach (var gateInput in gateInputs)
        {
            var match = gateInputRegex.Match(gateInput);

            var wireA = GetWire(match.Groups["wireA"].Value, wires);
            var wireB = GetWire(match.Groups["wireB"].Value, wires);
            var wireOut = GetWire(match.Groups["wireOut"].Value, wires);

            switch (match.Groups["gate"].Value)
            {
                case "AND":
                    gates.Add(new AndGate(wireA, wireB, wireOut));
                    break;
                case "OR":
                    gates.Add(new OrGate(wireA, wireB, wireOut));
                    break;
                case "XOR":
                    gates.Add(new XorGate(wireA, wireB, wireOut));
                    break;
            }
        }

        return (wires, gates);
    }

    private static Wire GetWire(string wireName, Dictionary<string, Wire> wires)
    {
        if (!wires.TryGetValue(wireName, out var wire))
        {
            wire = new Wire(wireName);
            wires.Add(wireName, wire);
        }

        return wire;
    }
}


internal class Wire
{
    private readonly string _name;

    public Wire(string name)
    {
        _name = name;
    }

    public string Name => _name;

    public void SetValueOnWire(bool value)
    {
        OnValueProduced(new ValueProducedEventArgs(value));
    }

    public event EventHandler<ValueProducedEventArgs> ValueProduced;

    protected void OnValueProduced(ValueProducedEventArgs e)
    {
        ValueProduced?.Invoke(this, e);
    }
}

internal abstract class Gate
{
    private readonly Wire _inputA;
    private readonly Wire _inputB;
    private readonly Wire _output;
    private bool? _otherInput;

    protected Gate(Wire inputA, Wire inputB, Wire output)
    {
        _inputA = inputA;
        _inputB = inputB;
        _output = output;

        _inputA.ValueProduced += OnInput;
        _inputB.ValueProduced += OnInput;
    }

    public Wire InputAWire => _inputA;
    public Wire InputBWire => _inputB;
    public Wire OutputWire => _output;

    private void OnInput(object? sender, ValueProducedEventArgs e)
    {
        if (_otherInput.HasValue)
        {
            _output.SetValueOnWire(GateLogic(_otherInput.Value, e.Value));
        }
        else
        {
            _otherInput = e.Value;
        }
    }

    protected abstract bool GateLogic(bool input1, bool input2);
}

internal class AndGate : Gate
{
    public AndGate(Wire inputA, Wire inputB, Wire output) : base(inputA, inputB, output) { }

    protected override bool GateLogic(bool input1, bool input2)
    {
        return input1 && input2;
    }
}

internal class OrGate : Gate
{
    public OrGate(Wire inputA, Wire inputB, Wire output) : base(inputA, inputB, output) { }

    protected override bool GateLogic(bool input1, bool input2)
    {
        return input1 || input2;
    }
}

internal class XorGate : Gate
{
    public XorGate(Wire inputA, Wire inputB, Wire output) : base(inputA, inputB, output) { }

    protected override bool GateLogic(bool input1, bool input2)
    {
        return input1 ^ input2;
    }
}

public class ValueProducedEventArgs
{
    private readonly bool _value;

    public ValueProducedEventArgs(bool value)
    {
        _value = value;
    }

    public bool Value => _value;
}

internal class OutputCollector
{
    private readonly Wire[] _wires;
    private readonly bool[] _collected;
    private long _collector;

    public OutputCollector(params Wire[] wires)
    {
        _wires = wires;
        _collected = new bool[_wires.Length];
        _collector = 0L;

        foreach (var wire in _wires)
        {
            wire.ValueProduced += OnOutputWireValueProduced;

        }
    }

    private void OnOutputWireValueProduced(object? sender, ValueProducedEventArgs e)
    {
        for (int z = 0; z < _wires.Length; z++)
        {
            if (ReferenceEquals(_wires[z], sender))
            {
                _collector ^= e.Value ? 1L << z : 0L;
                _collected[z] = true;
            }
        }
    }

    public bool IsOutputComplete(out long value)
    {
        if (_collected.All(collected => collected))
        {
            value = _collector;
            return true;
        }

        value = -1L;
        return false;
    }
}


internal class InputSetter
{
    private readonly Wire[] _wires;

    public InputSetter(params Wire[] wires)
    {
        _wires = wires;
    }

    public void SetInput(long input)
    {
        Console.WriteLine($"Setting input {input:B}");
        for (var i = 0; i < _wires.Length; i++)
        {
            _wires[i].SetValueOnWire(0 < (input & (1L << i)));
            Console.Write(".");
        }
        Console.WriteLine();
    }
}