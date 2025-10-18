using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ABTest : MonoBehaviour
{
    public Image img;
    void Start()
    {
        //  第一步加载AB包        同一个AB包不能重复加载
        AssetBundle ab = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/model");
        //  第二步加载包里的资源
        //  一般泛型或者有Type的那个方法,不然同名但不同类型的资源不好区分
        //  Lua里是没有泛型的,所以Type的也要学一下
        //GameObject obj = ab.LoadAsset<GameObject>("Cube");
        GameObject obj = ab.LoadAsset("Cube", typeof(GameObject)) as GameObject;
        Instantiate(obj);

        //  异步加载,协程   好久没用有点忘了
        StartCoroutine(LoadABRes("picture", "quanlity_1"));


        //  卸载AB包,参数为true时则把AB所有资源都删除,false则只删AB包,保留资源
        //  所以一般都是false
        //  卸载单个
        ab.Unload(false);
        //  卸载全部
        AssetBundle.UnloadAllAssetBundles(false);



        //  AB包依赖:一个资源上用了别的AB包中的资源时候,如果只加载自身的AB包,那么通过它创建对象时会出现资源丢失的情况
        //  我们就说这两个包是依赖的
        //  这个时候需要把依赖包一起加载才能正常显示

        //  第一步:加载AB包
        AssetBundle ab2 = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/model");
        //  第二步:加载主包
        AssetBundle abMain = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/PC");
        //  第三步:从主包中加载固定文件
        AssetBundleManifest abFest = abMain.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
        //  第四步:从固定文件中得到 目标包 的依赖信息
        string[] strs = abFest.GetAllDependencies("model");
        //  第五步:循环创建依赖包
        for(int i = 0; i < strs.Length; i++)
        {
            //  如果还需要更多其他逻辑的使用可以存起来
            AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/" + strs[i]);
        }

        //  小缺陷:如果只需要获得AB包中某一个资源的依赖资源,是无法单独获得它们的,这个方法获得AB包中所有资源的所有依赖包
        //  而不能单独获得某个资源的依赖包
        //  但如果知道目标资源的依赖包是哪些则可以直接获取,不用加载主包,像正常的加载AB包一样
    }

    IEnumerator LoadABRes(string ABName, string resName)
    {
        //  第一步 加载AB包
        AssetBundleCreateRequest abcr = AssetBundle.LoadFromFileAsync(Application.streamingAssetsPath + "/" + ABName);
        yield return abcr;
        //  第二步 加载资源
        AssetBundleRequest abq = abcr.assetBundle.LoadAssetAsync(resName, typeof(Sprite));
        yield return abq;
        img.sprite = abq.asset as Sprite;
    }

}
