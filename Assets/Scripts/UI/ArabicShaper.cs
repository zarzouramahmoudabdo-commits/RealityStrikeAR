using System;
using System.Collections.Generic;

namespace RealityStrike.UI
{
    /// <summary>
    /// Converts logical Arabic text into text that the legacy UI Text component can draw:
    /// letters are replaced by their joined presentation forms (isolated, initial, medial, final)
    /// and the line is reversed for right-to-left display. Latin letters and digits keep their order.
    /// Diacritics (tashkeel) are removed. Keep strings short; wrapped Arabic lines are not supported.
    /// </summary>
    public static class ArabicShaper
    {
        // Row layout: { letter, isolated, final, initial, medial }. Zero means the form does not exist.
        private static readonly int[][] Rows =
        {
            new[] { 0x0621, 0xFE80, 0, 0, 0 },
            new[] { 0x0622, 0xFE81, 0xFE82, 0, 0 },
            new[] { 0x0623, 0xFE83, 0xFE84, 0, 0 },
            new[] { 0x0624, 0xFE85, 0xFE86, 0, 0 },
            new[] { 0x0625, 0xFE87, 0xFE88, 0, 0 },
            new[] { 0x0626, 0xFE89, 0xFE8A, 0xFE8B, 0xFE8C },
            new[] { 0x0627, 0xFE8D, 0xFE8E, 0, 0 },
            new[] { 0x0628, 0xFE8F, 0xFE90, 0xFE91, 0xFE92 },
            new[] { 0x0629, 0xFE93, 0xFE94, 0, 0 },
            new[] { 0x062A, 0xFE95, 0xFE96, 0xFE97, 0xFE98 },
            new[] { 0x062B, 0xFE99, 0xFE9A, 0xFE9B, 0xFE9C },
            new[] { 0x062C, 0xFE9D, 0xFE9E, 0xFE9F, 0xFEA0 },
            new[] { 0x062D, 0xFEA1, 0xFEA2, 0xFEA3, 0xFEA4 },
            new[] { 0x062E, 0xFEA5, 0xFEA6, 0xFEA7, 0xFEA8 },
            new[] { 0x062F, 0xFEA9, 0xFEAA, 0, 0 },
            new[] { 0x0630, 0xFEAB, 0xFEAC, 0, 0 },
            new[] { 0x0631, 0xFEAD, 0xFEAE, 0, 0 },
            new[] { 0x0632, 0xFEAF, 0xFEB0, 0, 0 },
            new[] { 0x0633, 0xFEB1, 0xFEB2, 0xFEB3, 0xFEB4 },
            new[] { 0x0634, 0xFEB5, 0xFEB6, 0xFEB7, 0xFEB8 },
            new[] { 0x0635, 0xFEB9, 0xFEBA, 0xFEBB, 0xFEBC },
            new[] { 0x0636, 0xFEBD, 0xFEBE, 0xFEBF, 0xFEC0 },
            new[] { 0x0637, 0xFEC1, 0xFEC2, 0xFEC3, 0xFEC4 },
            new[] { 0x0638, 0xFEC5, 0xFEC6, 0xFEC7, 0xFEC8 },
            new[] { 0x0639, 0xFEC9, 0xFECA, 0xFECB, 0xFECC },
            new[] { 0x063A, 0xFECD, 0xFECE, 0xFECF, 0xFED0 },
            new[] { 0x0640, 0x0640, 0x0640, 0x0640, 0x0640 },
            new[] { 0x0641, 0xFED1, 0xFED2, 0xFED3, 0xFED4 },
            new[] { 0x0642, 0xFED5, 0xFED6, 0xFED7, 0xFED8 },
            new[] { 0x0643, 0xFED9, 0xFEDA, 0xFEDB, 0xFEDC },
            new[] { 0x0644, 0xFEDD, 0xFEDE, 0xFEDF, 0xFEE0 },
            new[] { 0x0645, 0xFEE1, 0xFEE2, 0xFEE3, 0xFEE4 },
            new[] { 0x0646, 0xFEE5, 0xFEE6, 0xFEE7, 0xFEE8 },
            new[] { 0x0647, 0xFEE9, 0xFEEA, 0xFEEB, 0xFEEC },
            new[] { 0x0648, 0xFEED, 0xFEEE, 0, 0 },
            new[] { 0x0649, 0xFEEF, 0xFEF0, 0, 0 },
            new[] { 0x064A, 0xFEF1, 0xFEF2, 0xFEF3, 0xFEF4 }
        };

        private static readonly Dictionary<char, int[]> Forms = BuildTable();

        private static Dictionary<char, int[]> BuildTable()
        {
            Dictionary<char, int[]> table = new Dictionary<char, int[]>(Rows.Length);
            for (int i = 0; i < Rows.Length; i++)
            {
                table[(char)Rows[i][0]] = Rows[i];
            }

            return table;
        }

        /// <summary>Shapes and reorders text for display. Text without Arabic letters is returned unchanged.</summary>
        public static string Shape(string text)
        {
            if (string.IsNullOrEmpty(text) || !ContainsArabic(text))
            {
                return text;
            }

            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = ShapeLine(lines[i]);
            }

            return string.Join("\n", lines);
        }

        private static bool ContainsArabic(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= 0x0600 && text[i] <= 0x06FF)
                {
                    return true;
                }
            }

            return false;
        }

        private static string ShapeLine(string line)
        {
            int n = line.Length;
            char[] shaped = new char[n];
            int count = 0;

            for (int i = 0; i < n; i++)
            {
                char c = line[i];
                if (IsTransparent(c))
                {
                    continue;
                }

                int[] row;
                if (!Forms.TryGetValue(c, out row))
                {
                    shaped[count++] = c;
                    continue;
                }

                int prev = PreviousLetterIndex(line, i);
                bool prevJoins = prev >= 0 && CanJoinNext(line[prev]);
                int next = NextLetterIndex(line, i);

                if (c == (char)0x0644 && next >= 0)
                {
                    int ligature = LamAlef(line[next], prevJoins);
                    if (ligature != 0)
                    {
                        shaped[count++] = (char)ligature;
                        i = next;
                        continue;
                    }
                }

                bool nextJoins = next >= 0 && row[3] != 0 && CanJoinPrev(line[next]);
                int code;
                if (prevJoins && nextJoins && row[4] != 0)
                {
                    code = row[4];
                }
                else if (prevJoins && row[2] != 0)
                {
                    code = row[2];
                }
                else if (nextJoins && row[3] != 0)
                {
                    code = row[3];
                }
                else
                {
                    code = row[1];
                }

                shaped[count++] = (char)code;
            }

            char[] visual = new char[count];
            Array.Copy(shaped, visual, count);
            Array.Reverse(visual);

            // Latin letters and digits must still read left to right, so reverse those runs back.
            int start = 0;
            while (start < visual.Length)
            {
                if (IsLeftToRight(visual[start]))
                {
                    int end = start;
                    while (end + 1 < visual.Length && IsLeftToRight(visual[end + 1]))
                    {
                        end++;
                    }

                    Array.Reverse(visual, start, end - start + 1);
                    start = end + 1;
                }
                else
                {
                    start++;
                }
            }

            return new string(visual);
        }

        private static bool IsTransparent(char c)
        {
            return c >= 0x064B && c <= 0x065F;
        }

        private static bool IsLeftToRight(char c)
        {
            return c < 0x0600 && char.IsLetterOrDigit(c);
        }

        private static bool CanJoinNext(char c)
        {
            int[] row;
            return Forms.TryGetValue(c, out row) && row[3] != 0;
        }

        private static bool CanJoinPrev(char c)
        {
            int[] row;
            return Forms.TryGetValue(c, out row) && row[2] != 0;
        }

        private static int PreviousLetterIndex(string line, int index)
        {
            int j = index - 1;
            while (j >= 0 && IsTransparent(line[j]))
            {
                j--;
            }

            return j >= 0 && Forms.ContainsKey(line[j]) ? j : -1;
        }

        private static int NextLetterIndex(string line, int index)
        {
            int j = index + 1;
            while (j < line.Length && IsTransparent(line[j]))
            {
                j++;
            }

            return j < line.Length && Forms.ContainsKey(line[j]) ? j : -1;
        }

        private static int LamAlef(char alef, bool prevJoins)
        {
            switch ((int)alef)
            {
                case 0x0622: return prevJoins ? 0xFEF6 : 0xFEF5;
                case 0x0623: return prevJoins ? 0xFEF8 : 0xFEF7;
                case 0x0625: return prevJoins ? 0xFEFA : 0xFEF9;
                case 0x0627: return prevJoins ? 0xFEFC : 0xFEFB;
                default: return 0;
            }
        }
    }
}
