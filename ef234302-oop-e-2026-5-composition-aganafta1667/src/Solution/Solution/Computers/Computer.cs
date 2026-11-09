using System;
using System.Reflection;

namespace Solution.Computers
{
    public class Computer
    {
        private Processor _processor;
        private Memory _memory;

        public Computer (Processor processor, Memory memory)
        {
            _processor = processor;
            _memory = memory;
        }
        public Processor Processor
        {
            get {return _processor;}
            set {_processor = value;}
        }
        public Memory Memory
        {
            get {return _memory;}
            set {_memory = value;}
        }
        public string GetInfo()
        {
            return $"Processor Brand: {Processor.Brand}, Kecepatan: {Processor.Speed.ToString().Replace(",",".")} GHz, Memory Kapasitas: {Memory.Capacity} GB, Tipe: {Memory.MemoryType}";
        }
    }
}