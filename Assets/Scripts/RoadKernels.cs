using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public static class RoadKernels
{
    public static float[] crossKernel =
    {
        0.0f, 1.0f, 0.0f,
        1.0f, 1.0f, 1.0f,
        0.0f, 1.0f, 0.0f
    };

    public static float[] straightVerticalKernel =
    {
        1.0f, 0.0f, 1.0f, 
        1.0f, 0.0f, 1.0f, 
        1.0f, 0.0f, 1.0f
    };

    public static float[] straightHorizontalKernel =
    {
        1.0f, 1.0f, 1.0f, 
        0.0f, 0.0f, 0.0f, 
        1.0f, 1.0f, 1.0f
    };

    public static float[] turnNorthWestKernel =
    {
        0.0f, 1.0f, 0.0f, 
        1.0f, 1.0f, 0.0f, 
        0.0f, 0.0f, 0.0f
    };

    public static float[] turnNorthEastKernel =
    {
        0.0f, 1.0f, 0.0f,
        1.0f, 1.0f, 0.0f, 
        0.0f, 0.0f, 0.0f
    };

    public static float[] turnSouthWestKernel =
    {
        0.0f, 0.0f, 0.0f, 
        1.0f, 1.0f, 0.0f, 
        0.0f, 1.0f, 0.0f
    };

    public static float[] turnSouthEastKernel =
    {
        0.0f, 0.0f, 0.0f, 
        0.0f, 1.0f, 1.0f, 
        0.0f, 1.0f, 0.0f
    };

    public static float[] splitNorthWestSouthKernel =
    {
        0.0f, 1.0f, 0.0f, 
        1.0f, 1.0f, 0.0f, 
        0.0f, 1.0f, 0.0f
    };

    public static float[] splitNorthEastSouthKernel =
    {
        0.0f, 1.0f, 0.0f, 
        0.0f, 1.0f, 1.0f, 
        0.0f, 1.0f, 0.0f
    };

    public static float[] splitWestNorthEastKernel =
    {
        0.0f, 1.0f, 0.0f, 
        1.0f, 1.0f, 1.0f, 
        0.0f, 0.0f, 0.0f
    };

    public static float[] splitWestSouthEastKernel =
    {
        0.0f, 0.0f, 0.0f, 
        1.0f, 1.0f, 1.0f, 
        0.0f, 1.0f, 0.0f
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
