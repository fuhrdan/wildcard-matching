//*****************************************************************************
//** 44. Wildcard Matching                                          leetcode **
//*****************************************************************************
//** A star can stretch, a question asks,                                    **
//** Through shifting strings, it wears no masks.                            **
//** With patterns bold, the match is found,                                 **
//** In ones and zeros, truth is bound.                                      **
//*****************************************************************************
bool isMatch(char* s, char* p) {
    int m = strlen(s);
    int n = strlen(p);

    bool* prev = (bool*)calloc(n + 1, sizeof(bool));
    bool* curr = (bool*)calloc(n + 1, sizeof(bool));
    bool retval = false;

    prev[0] = true;

    for(int j = 0; j < n; j++)
    {
        if (p[j] == '*') prev[j + 1] = prev[j];
        else break;
    }

    for(int i = 0; i < m; i++)
    {
        curr[0] = false;
        for(int j = 0; j < n; j++)
        {
            if(p[j] == '*') curr[j + 1] = curr[j] || prev[j + 1];
            else if (p[j] == '?' || s[i] == p[j]) curr[j + 1] = prev[j];
            else curr[j + 1] = false;
        }
    bool* temp = prev;
    prev = curr;
    curr = temp;

    }

    retval = prev[n];
    free(prev);
    free(curr);
    return retval;

}