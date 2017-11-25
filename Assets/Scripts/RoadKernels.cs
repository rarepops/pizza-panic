using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public static class RoadKernels
{
    public readonly static float[] crossKernel =  
    {
        1,0,1,
        0,0,0,
        1,0,1
    };

    public readonly static float[] straightVerticalKernel =
    {
        1,0,1,
        1,0,1,
        1,0,1
    };

    public readonly static float[] straightHorizontalKernel =
    {
        1,1,1,
        0,0,0,
        1,1,1
    };

    public readonly static float[] turnNorthWestKernel =
    {
        1,0,1,
        0,0,1,
        1,1,1,
    };

    public readonly static float[] turnNorthEastKernel =
    {
        1,0,1,
        1,0,0,
        1,1,1
    };

    public readonly static float[] turnSouthWestKernel =
    {
        1,1,1,
        0,0,1,
        1,0,1

    };

    public readonly static float[] turnSouthEastKernel =
    {
        1,1,1,
        1,0,0,
        1,0,1
    };

    public readonly static float[] splitNorthWestSouthKernel =
    {
        1,0,1,
        0,0,1,
        1,0,1
    };

    public readonly static float[] splitNorthEastSouthKernel =
    {
        1,0,1,
        1,0,0,
        1,0,1
    };

    public readonly static float[] splitWestNorthEastKernel =
    {
        1,0,1,
        0,0,0,
        1,1,1
    };

    public readonly static float[] splitWestSouthEastKernel =
    {
        1,1,1,
        0,0,0,
        1,0,1
    };
}

public enum RoadType
{
    Cross, 

    StraightVertical, 
    StraightHorizontal, 

    TurnNorthWest, 
    TurnNorthEast, 
    TurnSouthWest, 
    TurnSouthEast, 

    SplitNorthWestSouth, 
    SplitNorthEastSouth, 
    SplitWestNorthEast, 
    SplitWestSouthEast, 

    Undefined
}
