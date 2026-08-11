using Godot;
using SunriseSunset;
using System;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SunriseSunset
{
    public class ObjectPool<T> where T : class
    {
        private readonly Channel<T> _channel;
        private readonly Func<T> _factory;

        public ObjectPool(int capacity, Func<T> factory)
        {
            _factory = factory;

            _channel = Channel.CreateBounded<T>(
                new BoundedChannelOptions(capacity)
                {
                    FullMode = BoundedChannelFullMode.DropOldest
                });
                _channel.Writer.TryWrite(_factory());
        }

        /// <summary>
        /// 租借对象。若对象池为空则返回由工厂方法创建的新对象。对象使用完毕后请使用<see cref="Return"/>方法归还。
        /// </summary>
        /// <returns>租借的对象</returns>
        public async ValueTask<T> RentAsync()
        {
            if (_channel.Reader.TryRead(out var obj))
            {
                return obj;
            }
            else
            {
                return _factory();
            }
        }

        /// <summary>
        /// 归还对象。若对象池已满则覆盖最旧的对象。
        /// </summary>
        /// <param name="obj">要归还的对象</param>
        /// <returns>归还是否成功</returns>
        public bool Return(T obj) => _channel.Writer.TryWrite(obj);
    }
}
