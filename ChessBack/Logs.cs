using System;
using System.Collections.Generic;

namespace GChees
{

    interface ILogs
    {
        public List<Log> Data { get; }

        public void AddLog((int x, int y) from, (int x, int y) to, Figure figure);

        public bool Contains(Figure figure);
    }

    struct Log
    {
        public Figure Figure { get; private set; }
        public readonly (int X, int Y) From;
        public readonly (int X, int Y) To;
        public Log((int x, int y) from, (int x, int y) to, Figure figure)
        {
            bool error = !figure.Board.IsValid(from.x, from.y) ||
                         !figure.Board.IsValid(to.x, to.y);
            if (error)
            {
                throw new Exception("Unable to create log");
            }
            Figure = figure;
            From = from;
            To = to;
        }
    }

    class Logs : ILogs
    {
        private readonly List<Log> _logs = [];
        public List<Log> Data { get => _logs; }

        public void AddLog((int x, int y) from, (int x, int y) to, Figure figure)
        {
            _logs.Add(new Log(from, to, figure));
        }

        public bool Contains(Figure figure)
        {
            foreach (Log log in Data)
            {
                if (log.Figure == figure)
                {
                    return true;
                }
            }
            return false;
        }
    }

}