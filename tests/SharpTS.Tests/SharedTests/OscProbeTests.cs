using SharpTS.Tests.Infrastructure;
using Xunit;

namespace SharpTS.Tests.SharedTests;

public class OscProbeTests
{
    [Theory, ModeData]
    public void MatchResult(ExecutionMode mode)
    {
        var source = """""
            const pick: any = (k: number): any => k === 0 ? "xab".matchAll(/(a)(b)?/g).next().value : k === 1 ? /(a)(b)?/.exec("xab") : "xab".match(/(a)(b)?/);
            for (let k = 0; k < 3; k++) {
                const m: any = pick(k);
                console.log(Object.keys(m).join(), JSON.stringify(m), Array.isArray(m), m instanceof Array);
                m.index = 7; m.extra = 1; console.log(m.index, m.extra);
                m.push("c"); console.log(m.length, m[3], m.join("-"));
                m[5] = "z"; console.log(m.length, 4 in m);
                m.length = 2; console.log(m.length, m[2], m.slice(1).join(), m.index);
                m.length = 0; console.log(m.length, m[0], "input" in m, m.input);
                delete m.input; console.log("input" in m);
                const f: any = Object.freeze(pick(k)); console.log(Object.isFrozen(f), f.length);
                const [whole, first, second] = pick(k); console.log(whole, first, second);
                const { index, input, groups } = pick(k); console.log(index, input, groups);
                const keys: string[] = []; for (const key in pick(k)) keys.push(key); console.log(keys.join());
                console.log(pick(k).map((x: any) => x + "!").join(), pick(k).concat(["q"]).length, pick(k).reverse().join());
            }
            const u: any = /(?<a>x)|(?<b>y)/.exec("x"); console.log(u.groups.a, u.groups.b === undefined, "b" in u.groups);
            console.log("a".replace(/a/, (...args: any[]): string => String(args.length)));
            """"";
        var expected = """""
            0,1,2,index,input,groups ["ab","a","b"] true true
            7 1
            4 c ab-a-b-c
            6 false
            2 undefined a 7
            0 undefined true xab
            false
            true 3
            ab a b
            1 xab undefined
            0,1,2,index,input,groups
            ab!,a!,b! 4 b,a,ab
            0,1,2,index,input,groups ["ab","a","b"] true true
            7 1
            4 c ab-a-b-c
            6 false
            2 undefined a 7
            0 undefined true xab
            false
            true 3
            ab a b
            1 xab undefined
            0,1,2,index,input,groups
            ab!,a!,b! 4 b,a,ab
            0,1,2,index,input,groups ["ab","a","b"] true true
            7 1
            4 c ab-a-b-c
            6 false
            2 undefined a 7
            0 undefined true xab
            false
            true 3
            ab a b
            1 xab undefined
            0,1,2,index,input,groups
            ab!,a!,b! 4 b,a,ab
            x true true
            3
            """"" + "\n";
        string output;
        try { output = TestHarness.Run(source, mode); } catch (System.Exception e) { output = e.ToString(); }
        if (output != expected.Replace("\r", "")) Assert.Fail("PROBE " + mode + "\n" + output);
    }
}
