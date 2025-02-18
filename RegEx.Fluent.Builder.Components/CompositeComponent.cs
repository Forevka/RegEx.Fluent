using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegEx.Fluent.Builder.Components;

using System.Collections.Generic;
using System.Text;

public class CompositeComponent : ICompositeComponent
{
    private readonly IEnumerable<IRegexComponent> _components;

    public CompositeComponent(IEnumerable<IRegexComponent> components)
    {
        _components = components;
    }

    public string Render()
    {
        var sb = new StringBuilder();
        foreach (var comp in _components)
        {
            sb.Append(comp.Render());
        }
        return sb.ToString();
    }

    public int Balance()
    {
        int balance = 0;
        foreach (var comp in _components)
        {
            if (comp is ICompositeComponent composite)
            {
                balance += composite.Balance();
            }
            else if (comp is GroupStartComponent || comp is NamedGroupStartComponent)
            {
                balance++;
            }
            else if (comp is GroupEndComponent)
            {
                balance--;
            }
        }
        return balance;
    }
}