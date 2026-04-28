using AddTwoNumbers;


//ListNode l1 = GenerateLists.GenerateList(new int[] { 2, 4, 3 });
//ListNode l2 = GenerateLists.GenerateList(new int[] { 5, 6, 4 });
//Response 7 0 8

//l1 = [9, 9, 9, 9, 9, 9, 9], l2 = [9, 9, 9, 9]
//ListNode l1 = GenerateLists.GenerateList(new int[] { 9, 9, 9, 9, 9, 9, 9 });
//ListNode l2 = GenerateLists.GenerateList(new int[] { 9, 9, 9, 9 });
//Response 8,9,9,9,0,0,0,1
//8 9 9 9 0 0 0 1

//ListNode l1 = GenerateLists.GenerateList(new int[] { 3, 7 });
//ListNode l2 = GenerateLists.GenerateList(new int[] { 9, 2 });
//Response 2,0,1



/*
Solution solution = new Solution();
ListNode result = solution.AddTwoNumbers(l1, l2);

ListNode l1Aux = result;
Console.WriteLine("Result: ");
while (l1Aux != null)
{
    Console.Write(l1Aux.val + " ");
    l1Aux = l1Aux.next;
}
*/

//string s = "abcabcbb";
string s = " ";

LengthOfLongestSubstring lenghOfLongestSubstring = new LengthOfLongestSubstring();
lenghOfLongestSubstring.InteratorString(s);