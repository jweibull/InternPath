using System;
using System.Collections.Generic;

// KATA — código funcional e ruim. Não compile junto com o snapshot.
// Checkpoint: identifique pelo menos 3 violações SOLID/Clean Code e refatore
// no estilo de src/InternPath (interfaces, serviços, DI).

public class GodCatalog
{
    public static List<Dictionary<string, object>> stuff = new List<Dictionary<string, object>>();
    public static List<Dictionary<string, object>> stuff2 = new List<Dictionary<string, object>>();

    public void DoAllTheThings(string op, string a, string b, string c)
    {
        if (op == "addp")
        {
            if (a == null || a == "" || a == " ")
            {
                Console.WriteLine("err");
                return;
            }
            foreach (var x in stuff)
            {
                if ((string)x["n"] == a)
                {
                    Console.WriteLine("dup");
                    return;
                }
            }
            var d = new Dictionary<string, object>();
            d["i"] = Guid.NewGuid().ToString();
            d["n"] = a;
            d["d"] = b;
            d["t"] = DateTime.Now;
            stuff.Add(d);
            Console.WriteLine("ok " + d["i"]);
            File.AppendAllText("log.txt", "added " + a + "\n");
        }
        else if (op == "listp")
        {
            for (var i = 0; i < stuff.Count; i++)
            {
                Console.WriteLine(stuff[i]["i"] + " " + stuff[i]["n"] + " " + stuff[i]["d"]);
            }
        }
        else if (op == "addd")
        {
            var found = false;
            Dictionary<string, object> p = null;
            foreach (var x in stuff)
            {
                if ((string)x["i"] == a)
                {
                    found = true;
                    p = x;
                }
            }
            if (!found)
            {
                Console.WriteLine("no project");
                return;
            }
            if (c == "Published" || c == "Draft")
            {
                var doc = new Dictionary<string, object>();
                doc["i"] = Guid.NewGuid().ToString();
                doc["pid"] = a;
                doc["f"] = b;
                doc["s"] = c;
                doc["t"] = DateTime.Now;
                stuff2.Add(doc);
                Console.WriteLine("ok");
                SqlFake.Exec("INSERT INTO Documents VALUES ('" + doc["i"] + "')");
            }
        }
        else if (op == "delp")
        {
            var has = false;
            foreach (var x in stuff2)
            {
                if ((string)x["pid"] == a) has = true;
            }
            if (has)
            {
                Console.WriteLine("cannot");
                return;
            }
            Dictionary<string, object> victim = null;
            foreach (var x in stuff)
            {
                if ((string)x["i"] == a) victim = x;
            }
            stuff.Remove(victim);
        }
    }
}

public class SqlFake
{
    public static void Exec(string sql)
    {
        Console.WriteLine("SQL: " + sql);
    }
}
