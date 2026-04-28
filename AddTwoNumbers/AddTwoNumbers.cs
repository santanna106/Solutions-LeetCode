using System;
using System.Collections.Generic;
using System.Text;

namespace AddTwoNumbers;


public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}
public class Solution
{
    private ListNode firstElementListResult = null;
    private ListNode lastElementListResult = null;
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        
        int lengthList1 = CountLengthList(l1);
        int lengthList2 = CountLengthList(l2);
        var infoListsData = GetBiggestListAndSmallestList(lengthList1, lengthList2);
        int lengthBiggestNumber = infoListsData.LengthBiggestNumber;
        int lengthSmallestNumber = infoListsData.LengthSmallestNumber;
        bool isList1Biggest = infoListsData.IsList1Biggest;
 
        this.lastElementListResult = this.firstElementListResult;

        if (isList1Biggest)
        {
            sumElementLists(l1, l2, lengthSmallestNumber);
        } else
        {
            sumElementLists(l2,l1 , lengthSmallestNumber);
        }


        return firstElementListResult;
    }

    public void sumElementLists(ListNode biggestList, ListNode smallestList, int lengthSmallestNumber)
    {
        int countElemetsAdd = 0;
        int NUMERICAL_BASE = 10;
        int memoryPreviousSum = 0;
        int positionPreviousSum = 0;
        int valNewElement = 0;
        bool isSumMemoryPreviousMorethanTen = false;
        while (biggestList != null)
        {
            if (countElemetsAdd < lengthSmallestNumber )
            {
                int summElement = smallestList.val + biggestList.val;
                int resultDivElement = summElement / NUMERICAL_BASE;
                int remainderDivElement = summElement % NUMERICAL_BASE;
                valNewElement = remainderDivElement;
               

                if ((memoryPreviousSum > 0) && (positionPreviousSum == countElemetsAdd))
                {
                    valNewElement = valNewElement + memoryPreviousSum;

                    int resultDivElementMemory = valNewElement / NUMERICAL_BASE;
                    int remainderDivElementMemory = valNewElement % NUMERICAL_BASE;

                    if (resultDivElementMemory > 0)
                    {
                        valNewElement = remainderDivElementMemory;
                        memoryPreviousSum = resultDivElementMemory;
                        positionPreviousSum = countElemetsAdd + 1;
                        isSumMemoryPreviousMorethanTen = true;
                    } else
                    {
                        memoryPreviousSum = 0;
                        positionPreviousSum = 0;
                    }

                }

                if (resultDivElement > 0 && !isSumMemoryPreviousMorethanTen)
                {
                    memoryPreviousSum = resultDivElement;
                    positionPreviousSum = countElemetsAdd + 1;
                }

                if (countElemetsAdd == 0)
                {
                    InitListResult(valNewElement);
                }
                else
                {
                   AddElementListResult(valNewElement);
                   isSumMemoryPreviousMorethanTen = false;
                }
                smallestList = smallestList.next;
            } else
            {
                valNewElement = biggestList.val;

                if ((memoryPreviousSum > 0) && (positionPreviousSum == countElemetsAdd))
                {
                    valNewElement = valNewElement + memoryPreviousSum;
                    memoryPreviousSum = 0;
                    positionPreviousSum = 0;
                }

                int resultDivElement = valNewElement / NUMERICAL_BASE;
                int remainderDivElement = valNewElement % NUMERICAL_BASE;

                if (resultDivElement > 0)
                {
                    memoryPreviousSum = resultDivElement;
                    positionPreviousSum = countElemetsAdd + 1;
                }

                AddElementListResult(remainderDivElement);
            } 
            biggestList = biggestList.next;
            countElemetsAdd++;
        }

        if ((memoryPreviousSum > 0) && (positionPreviousSum == countElemetsAdd))
        {
            AddElementListResult(memoryPreviousSum);
        }
    }

    public void InitListResult(int val)
    {
        if (this.firstElementListResult == null)
        {
            this.firstElementListResult = new ListNode(val, null);
            this.lastElementListResult = this.firstElementListResult;
        }
    }
    public void AddElementListResult(int val)
    {
        //InitListResult(firstElementListResult, lastElementListResult, val);
        ListNode newElement = new ListNode(val, null);
        this.lastElementListResult.next = newElement;
        this.lastElementListResult = newElement;
    }

    public (int LengthBiggestNumber, int LengthSmallestNumber, bool IsList1Biggest) GetBiggestListAndSmallestList(int length1, int length2)
    {
        int lengthBiggestNumber = 0;
        int lengthSmallestNumber = 0;
        bool isList1Biggest = false;
        if (length1 > length2)
        {
            lengthBiggestNumber = length1;
            lengthSmallestNumber = length2;
            isList1Biggest = true;
        }
        else
        {
            lengthBiggestNumber = length2;
            lengthSmallestNumber = length1;
        }
        return (lengthBiggestNumber, lengthSmallestNumber, isList1Biggest);
    }

    public int CountLengthList(ListNode list)
    {
        int lengthList = 0;
        while (list != null)
        {
            ++lengthList;
            list = list.next;
        }
        return lengthList;
    }
}

