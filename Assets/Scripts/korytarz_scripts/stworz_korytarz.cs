using StarterAssets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.LightTransport;
using UnityEngine.Rendering;
using UnityEngine.Rendering.LookDev;
using UnityEngine.UIElements;
using static korytarzInstantiate;
using static UnityEditor.PlayerSettings;

public class korytarzInstantiate : MonoBehaviour
{
    public GameObject k_bez_drzwi;
    public GameObject k_z_drzwi;
    public int liczba_pokoi;

    public GameObject p1;
    public WorldItemSpawner itemSpawner;

    public Vector3 Poz_start;
    public Vector3 Poz_start_player;

    private List<GameObject> instancje = new List<GameObject>();

    private List<_pokoj> pokoje_wszystkie = new List<_pokoj>();
    private List<_pokoj> pokoje_nieZapisane = new List<_pokoj>();

    public List<Vector3> lista_pozycji_korytarza = new List<Vector3>();

    public List<GameObject> puzzles = new List<GameObject>();
    private Dictionary<int, Vector3> checkPoints = new Dictionary<int, Vector3>();
    private Vector3 current_checkpoint;
    public int ile_checkpoints;
    public _pokoj final_room;

    public GameObject enemy;
    public GameObject finale_instance;
    public bool gameFinished=false;
    


    System.Random rnd = new System.Random();




    void Start()
    {
        if (ile_checkpoints == null)
        {
            ile_checkpoints = 2;
        }
        //stworz_korytwarz();
        stworz_korytarz_z_graf();
        gameFinished = false;




    }

    public void new_checkpoint(Vector3 pos)
    {
        current_checkpoint = pos;
    }
    public Vector3 get_checkpoint()
    {
        return current_checkpoint;
    }

    public class typ_pokoj
    {
        public GameObject p;
        public int ilosc; //ilosc pokoi, -1 jezeli dowolna ilosc 
        public typ_pokoj(GameObject p, int ilosc)
        {
            this.p = p;
            this.ilosc = ilosc;

        }
    }




    public class _pokoj
    {
        public GameObject _p;
        public GameObject instancja_p;


        public int id;
        public Vector2 location;
        public Vector3 location_v3;
        public int _key = 0; //<- ID obiejktow jakie mozna otrzymac po rozwiazaniu zagadki 
        public int _lock = 0;// <- ID objektu ktory odblokowuje do pokoju drzwi (gdy = 0 to nie potrzeba klucza) 
        public Color key_color;
        public Color lock_color;
        public bool checkpoint = false;
        public int typ_puzli = -1;


        public _pokoj(int id, Vector2 location, GameObject _p, int typ_puzli)
        {
            this.id = id;
            this.location = location;
            this._p = _p;
            this.typ_puzli = typ_puzli;
        }
        public void set_colors(int ile_pokoi)
        {
            key_color = Color.HSVToRGB((float)(_key) / (float)(ile_pokoi), 1f, 1f);
            lock_color = Color.HSVToRGB((float)(_lock) / (float)(ile_pokoi), 1f, 1f);
        }

        public void set_sprite_colors()
        {
            Transform pom_l = find_child(instancja_p, "sprite_left");
            Transform pom_r = find_child(instancja_p, "sprite_right");
            if (pom_l)
            {
                TextMeshPro sprite = pom_l.GetComponent<TextMeshPro>();
                if (sprite)
                {
                    sprite.color = key_color;
                    sprite.text = (String)("key " + _key);
                }
                else Debug.Log("sprite doesnt exist on door");

            }
            if (pom_r)
            {
                TextMeshPro sprite = pom_r.GetComponent<TextMeshPro>();
                if (sprite)
                {
                    if (_lock != 0)
                    {
                        sprite.color = lock_color;
                        sprite.text = (String)("unlock " + _lock);
                    }
                    else { sprite.text = (String)("START"); }
                }
                else Debug.Log("sprite doesnt exist on door");

            }
        }
        public void set_door_keys()
        {
            door_key(find_child(instancja_p, "door_left"));
            door_key(find_child(instancja_p, "door_right"));
        }
        private void door_key(Transform d)
        {
            if (d)
            {
                door_data door = d.GetComponent<door_data>();
                if (door)
                {
                    door.set_keys(_lock);
                }
                else Debug.Log("door_data doesnt exist on door");

                DoorKeyColor doorColor = d.GetComponentInChildren<DoorKeyColor>(true);
                if (doorColor != null)
                {
                    doorColor.SetRequiredKey(_lock != 0 ? _lock : -1);
                }
            }
        }
        private Transform find_child(GameObject b, string tag)
        {
            Transform[] children = b.GetComponentsInChildren<Transform>();
            foreach (Transform child in children)
            {
                if (child.CompareTag(tag))
                {
                    //Debug.Log("Found: " + child.name); 
                    return child;
                }
            }
            return null;
        }

    }





    public void stworz_korytarz_z_graf()
    {
        //resetowanie 

        HotbarController inventory = GameObject.FindGameObjectWithTag("inventory").GetComponent<HotbarController>();
        if (inventory == null) Debug.Log("cannot find inventory");
        else inventory.key = -1;
        destroy_korytarz();
        gameFinished = false;

        //int ile_pokoi = ilePokoi();
        int ile_pokoi = liczba_pokoi;
        int grid_s = grid_size(ile_pokoi);
        Dictionary<Vector2, float> graf_wagi = new Dictionary<Vector2, float>();
        Dictionary<Vector2, float> graf_grid = new Dictionary<Vector2, float>();
        Dictionary<Vector2, _pokoj> pokoje = new Dictionary<Vector2, _pokoj>(); //przechowywa pokoje
        //List<Vector3> lista_pozycji_korytarza = new List<Vector3>();

        ///przyznaczanie randomowo pokoi na siatce grid_s x grid_s
        List<Vector2> wolne_miejsca_grid = new List<Vector2>();

        ///inicjalizacja wszystkich slownikow/list i przypisanie miejsc na siatce za pomoca 'rand'
        for (int i = 0; i < grid_s; i++)
        {
            for (int j = 0; j < grid_s; j++)
            {
                Vector2 pom = new Vector2(i, j);
                graf_grid[new Vector2(i, j)] = -1;
                wolne_miejsca_grid.Add(pom);
            }
        }


        int typ_pokoju = 0;
        //losowanie 'pewniakow', tak aby korytarze byly zawsze polaczone ze soba 
        for (int i = 0; i < grid_s; i++)
        {
            int random_miejsce = rnd.Next(grid_s);
            Vector2 miejsce_wylosowane = new Vector2(i, random_miejsce);
            pokoje[miejsce_wylosowane] = (new _pokoj(i, miejsce_wylosowane, p1, typ_pokoju));
            graf_grid[miejsce_wylosowane] = 1;
            wolne_miejsca_grid.Remove(miejsce_wylosowane);
            if (typ_pokoju >= puzzles.Count - 1)
            {
                typ_pokoju = 0;
            }
            else { typ_pokoju++; }

        }
        //losowanie reszty pokoi
        for (int i = 0; i < ile_pokoi - grid_s; i++)
        {
            int random_miejsce = rnd.Next(wolne_miejsca_grid.Count);
            Vector2 miejsce_wylosowane = wolne_miejsca_grid[random_miejsce];
            pokoje[miejsce_wylosowane] = (new _pokoj(i, miejsce_wylosowane, p1, typ_pokoju));
            graf_grid[miejsce_wylosowane] = 1;
            wolne_miejsca_grid.RemoveAt(random_miejsce);
            if (typ_pokoju >= puzzles.Count - 1)
            {
                typ_pokoju = 0;
            }
            else { typ_pokoju++; }

        }

        //losowanie checkpointow
        for (int i = 0; i < ile_checkpoints; i++)
        {
            Vector3 checkpoint = lista_pozycji_korytarza[rnd.Next(lista_pozycji_korytarza.Count)];
        }

        Vector2 pokoj_pocz = pokoje.Keys.ElementAt(rnd.Next(pokoje.Count)); // losowanie pokoju poczatkowego 

        // Debug.Log("grid:");print_graf(graf_grid, grid_s);

        //stawianie kluczy do pokoi na postawie scieszki
        Dictionary<Vector2, List<Vector2>> graf_sasiedztw = graf_sasiedztwa(pokoje);
        List<Vector2> path = znajdz_droge(graf_sasiedztw, pokoj_pocz);

        int key = 0;

        if (path != null)
        {
            foreach (Vector2 pokoj in path)
            {
                if (pokoje.ContainsKey(pokoj))
                {
                    pokoje[pokoj]._lock = key;
                    key++;
                    pokoje[pokoj]._key = key;
                    pokoje[pokoj].set_colors(pokoje.Count);
                    pokoje_wszystkie.Add(pokoje[pokoj]);
                    final_room = pokoje[pokoj];
                }
                else Debug.Log("nie istnieje pokoj " + pokoj);
            }
        }
        else { Debug.Log("no path..?"); }

        collider_helpers(true);
        Vector3 width_room = get_width(p1);
        Vector3 width_korytarz = get_width(k_z_drzwi);
        Vector3 width_korytarz_bez_drzwi = get_width(k_bez_drzwi);


        Vector3 pos;
        //instancjonowanie korytarza

        for (int i = -1; i < grid_s; i++)
        {
            Vector2 pom = new Vector2(i, -1);
            float buffer_x = pom[0] * (width_room[0] + width_korytarz[0]);
            float buffer_z = pom[1] * (width_room[2] + width_korytarz[0]);
            pos = new Vector3(Poz_start.x + buffer_x + (width_room[0] + width_korytarz[0]) / 2, Poz_start.y, buffer_z + (width_room[2] + width_korytarz[0]) / 2);
            GameObject c = Instantiate(k_bez_drzwi, pos, Quaternion.identity);
            adjust_wall(c, true, true);

            lista_pozycji_korytarza.Add(pos);

            float scale = (width_room[2] + width_korytarz[0] - width_korytarz[2]) / width_korytarz_bez_drzwi[2];
            c.gameObject.transform.localScale = new Vector3(1, 1, scale);
            instancje.Add(c);
            for (int j = 0; j < grid_s; j++)
            {

                pom = new Vector2(i, j);
                buffer_x = pom[0] * (width_room[0] + width_korytarz[0]);
                buffer_z = pom[1] * (width_room[2] + width_korytarz[0]);
                //pokoje
                if (pokoje.ContainsKey(pom))
                {
                    pokoje[pom].location_v3 = new Vector3(Poz_start.x + buffer_x, Poz_start.y, buffer_z);
                    set_room(pokoje[pom]);


                    if (pokoje[pom].location == pokoj_pocz)
                    {

                        Poz_start_player = new Vector3(Poz_start.x + buffer_x, Poz_start.y, buffer_z);

                        ustaw_gracz(Poz_start_player);

                    }

                }
                //korytarz
                GameObject b = Instantiate(k_z_drzwi, new Vector3(Poz_start.x + buffer_x + (width_room[0] + width_korytarz[0]) / 2, Poz_start.y, buffer_z), Quaternion.identity);
                b.TryGetComponent<korytarz_segment>(out korytarz_segment kor_segment);
                adjust_doors(b, graf_grid, pom);

                pos = new Vector3(Poz_start.x + buffer_x + (width_room[0] + width_korytarz[0]) / 2, Poz_start.y, buffer_z + (width_room[2] + width_korytarz[0]) / 2);
                c = Instantiate(k_bez_drzwi, pos, Quaternion.identity);
                lista_pozycji_korytarza.Add(pos);

                if (j == grid_s - 1)
                {
                    adjust_wall(c, true, false);
                }
                else adjust_wall(c, false, false);

                c.gameObject.transform.localScale = new Vector3(1, 1, scale);


                instancje.Add(b);
                instancje.Add(c);
            }
        }
        //to losouje polozenia dla przeciwnika 
        Vector3 pozycja_przeciwnika = ustaw_miejsce_przeciwnika(true);

        //to mozesz zakomentowac jesli go sama ustawiasz: 
        //ustaw_przeciwnik(pozycja_przeciwnika);


        if (itemSpawner != null) itemSpawner.SpawnItems(Poz_start_player, lista_pozycji_korytarza);

        collider_helpers(false);
        current_checkpoint = Poz_start_player;

    }

    private void collider_helpers(bool is_on)
    {
        foreach (GameObject go in instancje)
        {
            BoxCollider bc = go.GetComponent<BoxCollider>();
            if (bc != null)
            {
                bc.enabled = is_on;
            }

        }
    }

    public void ustaw_gracz(Vector3 pos)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            //aby player sie nie ruszal podczas przeniesienia
            CharacterController cc = player.GetComponent<CharacterController>();
            FirstPersonController fps = player.GetComponent<FirstPersonController>();
            fps.enabled = false; cc.enabled = false;

            player.transform.position = pos;

            cc.enabled = true; fps.enabled = true;


        }
        else Debug.Log("player not found");

    }


    public Vector3 ustaw_miejsce_przeciwnika(bool czy_losowe)
    {
        if (lista_pozycji_korytarza.Count == 0)
        {
            Debug.Log("nie ma jeszcze korytarza, lista opcji pusta");
            return new Vector3(-1, -1, -1);
        }
        if (!czy_losowe) return lista_pozycji_korytarza[0];
        int pos = rnd.Next(lista_pozycji_korytarza.Count);
        //Debug.Log("wyolosowana pozycja " + pos);
        return lista_pozycji_korytarza[pos];
    }

    private void adjust_doors(GameObject b, Dictionary<Vector2, float> graf_grid, Vector2 pom)
    {
        Vector2 pom2 = new Vector2(pom[0] + 1, pom[1]);
        Transform wall_r = find_child(b, "wall_right");
        Transform wall_l = find_child(b, "wall_left");



        if (!graf_grid.ContainsKey(pom) || graf_grid.ContainsKey(pom) && graf_grid[pom] == -1)
        {
            wall_l.localScale = new Vector3(5.38f, 0.159999982f, 1.39999998f);
            wall_l.localPosition = new Vector3(-2.6f, 0, 0);
        }
        if (!graf_grid.ContainsKey(pom2) || graf_grid.ContainsKey(pom2) && graf_grid[pom2] == -1)
        {
            wall_r.localScale = new Vector3(5.38f, 0.159999982f, 1.39999998f);
            wall_r.localPosition = new Vector3(2.6f, 0, 0);
        }

    }
    private void adjust_wall(GameObject kor, bool extra_wall, bool right)
    {
        Transform wall = find_child(kor, "extra_wall");
        if (wall == null) { Debug.Log("cannot find child"); return; }
        if (extra_wall)
        {
            if (right) { wall.localPosition = new Vector3(0f, 0f, -2.6f); }
            else wall.localPosition = new Vector3(0f, 0f, 2.6f);
        }
        else Destroy(wall.gameObject);
    }

    public Transform find_child(GameObject b, string tag)
    {
        Transform[] children = b.GetComponentsInChildren<Transform>();
        foreach (Transform child in children)
        {
            if (child.CompareTag(tag))
            {
                //Debug.Log("Found: " + child.name); 
                return child;
            }
        }
        return null;
    }


    private int grid_size(int il_pokoji)
    {
        ///wybiera najmniejsza liczbe ktorej potega jest wieksza od ilosci pokoi
        int i = 0;
        while (i * i < il_pokoji) { i++; }
        // Debug.Log("grid " + i + "x" + i);
        return i;
    }

    private Dictionary<Vector2, List<Vector2>> graf_sasiedztwa(Dictionary<Vector2, _pokoj> pokoje)
    {
        List<Vector2> vertices = new List<Vector2>(pokoje.Keys);

        Dictionary<Vector2, List<Vector2>> adjacency = new Dictionary<Vector2, List<Vector2>>();

        foreach (Vector2 v in vertices)
        {
            adjacency[v] = new List<Vector2>();

            foreach (Vector2 other in vertices)
            {
                if (Mathf.Abs(v.x - other.x) == 1)
                {
                    adjacency[v].Add(other);
                }
            }
        }
        return adjacency;
    }

    private List<Vector2> znajdz_droge(Dictionary<Vector2, List<Vector2>> adjacency, Vector2 start)
    {
        List<Vector2> wynik = new List<Vector2>();
        HashSet<Vector2> odwiedzone = new HashSet<Vector2>();

        dfs(start, adjacency, wynik, odwiedzone);

        return wynik;
    }

    private void dfs(Vector2 current, Dictionary<Vector2, List<Vector2>> adjacency, List<Vector2> wynik, HashSet<Vector2> odwiedzone)
    {
        if (odwiedzone.Contains(current))
            return;

        odwiedzone.Add(current);
        wynik.Add(current);
        foreach (Vector2 sasiad in adjacency[current])
        {
            if (!odwiedzone.Contains(sasiad))
            {
                dfs(sasiad, adjacency, wynik, odwiedzone);
            }
        }
    }


    public void set_room(_pokoj pokoj)
    {
        GameObject a = Instantiate(pokoj._p, pokoj.location_v3, Quaternion.identity);
        pokoj.instancja_p = a;
        instancje.Add(a);
        //pokoj.typ_puzli = 4;

        Transform puzzleBox = find_child(a, "puzzlebox");
        if (puzzleBox != null)
        {
            if (puzzles.Count > pokoj.typ_puzli)
            {
                GameObject puzzle_i = Instantiate(puzzles[pokoj.typ_puzli], puzzleBox.position, Quaternion.identity, a.transform);
                if (pokoj.typ_puzli == 4)
                {
                    puzzle_i.transform.localPosition += new Vector3(0, 0, -0.8f);
                    puzzle_i.transform.Rotate(0, 180, 0);
                }
                BasePuzzle puzzle = puzzle_i.gameObject.GetComponent<BasePuzzle>();
                if (puzzle != null)
                {
                    puzzle.key = pokoj._key;


                }
                else Debug.Log("cant find puzzle script");
                Destroy(puzzleBox.gameObject);
            }
            else Debug.Log("erm.. " + pokoj.typ_puzli + " " + puzzles.Count);
        }
        else Debug.Log("cant find puzzlebox!");
        //set_puzzle_type(a, t);

        pokoj.set_door_keys();
        pokoj.set_sprite_colors();

    }
    private void print_graf(Dictionary<Vector2, float> pom, int n)
    {
        string s = "\n";
        for (int i = 0; i < n; i++)
        {

            for (int j = 0; j < n; j++)
            {
                s += pom[new Vector2(i, j)].ToString() + " * ";
            }
            s += "\n";

        }
        Debug.Log(s);
    }

    private Vector3 get_width(GameObject pom)
    {
        //pobieranie wielkosci segemntow na podstawie box collider wewnatrz prefabu
        //instantianizacja i destrukcja po pobiorze wielkosci elementu
        GameObject pom0 = Instantiate(pom, new Vector3(0, 0, 0), Quaternion.identity);
        Vector3 size_object = (pom0.GetComponent<Collider>().bounds.size);
        Destroy(pom0);
        return size_object;
    }


    public void destroy_korytarz(bool except_final_room =false)
    {
        if (!except_final_room)
        {
            foreach (GameObject var in instancje)
            {
                Destroy(var);
            }
            pokoje_wszystkie.Clear();
            if (itemSpawner != null) itemSpawner.ClearSpawnedItems();
            instancje.Clear();
            lista_pozycji_korytarza.Clear();
            pokoje_nieZapisane.Clear();
        }
        else
        {
            foreach (GameObject var in instancje)
            {
                if (var != final_room.instancja_p)
                {
                    Destroy(var);
                }
            }
            pokoje_wszystkie.Clear();
            if (itemSpawner != null) itemSpawner.ClearSpawnedItems();
            instancje.Clear();
            instancje.Add(final_room.instancja_p);
            lista_pozycji_korytarza.Clear();
            pokoje_nieZapisane.Clear();
            enemy.SetActive(false);
        }



    }

    public void finish_procedure()
    {
        destroy_korytarz(true);
        if (finale_instance)
        {
            Instantiate(finale_instance,final_room.location_v3,Quaternion.identity);
        }
        
    }

    public void AddRoomDone(int puzzle_key)
    {
        foreach (_pokoj p in pokoje_wszystkie)
        {
            if (p._key == puzzle_key)
            {
                Debug.Log("Dodajemy ten pokoj do pokoi skonczonych ale nie zapisanych!");

                pokoje_nieZapisane.Add(p);
                //Debug.Log("instancja istnieje w liscie. usuwamy istniejacy pokoj");
                

            }
        }
    }
    public void ResetUnsavedRooms_and_GetKeys()
    {
        foreach (_pokoj p in pokoje_nieZapisane)
        {

            Debug.Log("instancja istnieje w liscie. usuwamy istniejacy pokoj");
            Destroy(p.instancja_p);
            Debug.Log("stawiamy go na nowo");
            set_room(p);


        }
        pokoje_nieZapisane.Clear();
    }
    public void save_rooms()
    {
        pokoje_nieZapisane.Clear();
    }



}
