using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1.Day24;

internal class CrossedWires
{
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