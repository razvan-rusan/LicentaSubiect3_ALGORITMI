void MTAB(int k, int n, char[] s, string cuv, bool[] b, StreamWriter sw)
{
    if (k>=n)
    {
        foreach (var el in s) sw.Write(el + " ");
        sw.WriteLine();
    } else
    {
        for (int i=0; i<n; i++)
        {
            if (k == 0 && cuv[i] != 'n') continue;
            if (k>=1)
            {
                if (s[k - 1] == cuv[i]) continue;
            }
            if (b[i]) continue;
            b[i] = true;
            s[k] = cuv[i];
            MTAB(k+1, n, s, cuv, b, sw);
            b[i] = false;
        }
    }
}


void MTAB_helper(string cuv)
{
    using (StreamWriter sw = new(@"../../../data.out")) {
        MTAB(0, cuv.Length, new char[cuv.Length], cuv, new bool[cuv.Length], sw);
    }
}

MTAB_helper("informatica");