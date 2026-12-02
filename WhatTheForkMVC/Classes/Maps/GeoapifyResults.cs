using System;
using System.Collections.Generic;

namespace WhatTheForkMVC.Classes.Maps
{
    public class GeocodeResponse
    {
        public List<GeocodeResult> Results { get; set; }
    }

    public class GeocodeResult
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
        public String Formatted { get; set; }
    }

    public class MatrixRequest
    {
        public String Mode { get; set; }
        public List<MatrixPoint> Sources { get; set; }
        public List<MatrixPoint> Targets { get; set; }
    }

    public class MatrixPoint
    {
        public double[] Location { get; set; }
    }

    public class MatrixResponse
    {
        public List<List<MatrixCell>> SourcesToTargets { get; set; }
    }

    public class MatrixCell
    {
        public double? Distance { get; set; }
        public double? Time { get; set; }
        public int TargetIndex { get; set; }
    }

    public class RouteResponse
    {
        public List<RouteResult> Results { get; set; }
    }

    public class RouteResult
    {
        public double Distance { get; set; }
        public double Time { get; set; }
        public List<RouteLeg> Legs { get; set; }
    }

    public class RouteLeg
    {
        public List<RouteStep> Steps { get; set; }
    }

    public class RouteStep
    {
        public double Distance { get; set; }
        public RouteInstruction Instruction { get; set; }
    }

    public class RouteInstruction
    {
        public String Text { get; set; }
    }
}
