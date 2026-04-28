using System;
using System.Collections.Generic;
using System.Text;

namespace AddTwoNumbers;

public class GenerateLists
{
    public static ListNode GenerateList(int[] listValues)
    {
        ListNode firstElementList = null;
        ListNode lastElementList = firstElementList;
        for (int i = 0; i < listValues.Length; i++)
        {
            if (i == 0)
            {
                firstElementList = new ListNode(listValues[i]);
                lastElementList = firstElementList;
            }
            else
            {
                lastElementList.next = new ListNode(listValues[i]);
                lastElementList = lastElementList.next;
            }
        }
        return firstElementList;
    }
}
