using System;
using System.Collections.Generic;
using UnityEngine;

namespace StarfoxVJ.Logic
{
    /// <summary>Position and heading on the rail at a given distance.</summary>
    public struct RailPose
    {
        public Vector3 Position;
        /// <summary>Heading in degrees around the Y axis (0 = +Z, 90 = +X).</summary>
        public float Yaw;
        public Vector3 Forward;
        public Vector3 Right;
    }

    /// <summary>
    /// The rail the ship flies along: a chain of straight pieces and flat turns (on the XZ plane).
    /// Built with a fluent API, e.g. new RailPath(Vector3.zero).Straight(500).Turn(90, 80).Straight(300).
    /// Positive turn angles turn right. Past the end the rail continues straight.
    /// </summary>
    public class RailPath
    {
        struct Segment
        {
            public float Start;
            public float Length;
            public Vector3 Origin;
            public double Yaw0;     // radians
            public bool IsTurn;
            public double Radius;
            public int Sign;        // +1 right, -1 left
        }

        readonly List<Segment> segments = new List<Segment>();
        Vector3 endPosition;
        double endYaw;

        public float Length { get; private set; }
        public int SegmentCount => segments.Count;

        public RailPath(Vector3 origin, float yawDegrees = 0f)
        {
            endPosition = origin;
            endYaw = yawDegrees * Math.PI / 180.0;
        }

        public RailPath Straight(float length)
        {
            if (length <= 0f) throw new ArgumentOutOfRangeException(nameof(length));
            var s = new Segment { Start = Length, Length = length, Origin = endPosition, Yaw0 = endYaw };
            segments.Add(s);
            endPosition = PoseOn(s, length, out endYaw);
            Length += length;
            return this;
        }

        public RailPath Turn(float angleDegrees, float radius)
        {
            if (radius <= 0f) throw new ArgumentOutOfRangeException(nameof(radius));
            if (Math.Abs(angleDegrees) < 1e-3f) throw new ArgumentOutOfRangeException(nameof(angleDegrees));
            double angle = Math.Abs(angleDegrees) * Math.PI / 180.0;
            var s = new Segment
            {
                Start = Length,
                Length = (float)(angle * radius),
                Origin = endPosition,
                Yaw0 = endYaw,
                IsTurn = true,
                Radius = radius,
                Sign = angleDegrees > 0 ? 1 : -1
            };
            segments.Add(s);
            endPosition = PoseOn(s, s.Length, out endYaw);
            Length += s.Length;
            return this;
        }

        public RailPose Evaluate(float distance)
        {
            if (distance < 0f) distance = 0f;
            Vector3 pos;
            double yaw;
            if (segments.Count == 0 || distance >= Length)
            {
                // Past the end: keep going straight.
                float extra = segments.Count == 0 ? distance : distance - Length;
                yaw = endYaw;
                pos = endPosition + Dir(yaw) * extra;
            }
            else
            {
                int i = FindSegment(distance);
                pos = PoseOn(segments[i], distance - segments[i].Start, out yaw);
            }
            return new RailPose
            {
                Position = pos,
                Yaw = (float)(yaw * 180.0 / Math.PI),
                Forward = Dir(yaw),
                Right = RightOf(yaw)
            };
        }

        int FindSegment(float distance)
        {
            int lo = 0, hi = segments.Count - 1;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (segments[mid].Start <= distance) lo = mid; else hi = mid - 1;
            }
            return lo;
        }

        static Vector3 PoseOn(Segment s, float along, out double yaw)
        {
            if (!s.IsTurn)
            {
                yaw = s.Yaw0;
                return s.Origin + Dir(s.Yaw0) * along;
            }
            // Circle centre is to the side we turn towards.
            Vector3 center = s.Origin + RightOf(s.Yaw0) * (float)(s.Radius * s.Sign);
            yaw = s.Yaw0 + s.Sign * along / s.Radius;
            return center - RightOf(yaw) * (float)(s.Radius * s.Sign);
        }

        static Vector3 Dir(double yaw) => new Vector3((float)Math.Sin(yaw), 0f, (float)Math.Cos(yaw));
        static Vector3 RightOf(double yaw) => new Vector3((float)Math.Cos(yaw), 0f, (float)-Math.Sin(yaw));
    }
}
