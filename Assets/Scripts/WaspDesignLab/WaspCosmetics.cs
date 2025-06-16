using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaspCosmetics : MonoBehaviour
{
    [SerializeField] private List<GameObject> baseCosmetics;
    [SerializeField] private List<GameObject> nonBaseCosmetics;
    // NOTE: start of nonBaseCosmetics[] = sosa,losa,stosa,ltosa,stola,yso,ylo,yla,rso,rlo,rla,bb,bs,bl,rb,rs,rl,bbb,bsb,blb,rbb,rsb,rlb,hw,bws(24),hws
    [SerializeField] private List<Trait> specialTraits;
    // NOTE: specialTraits[] = Ecto,Endo,ShortOvi,LongOvi,FlexAb,Venom1,Venom2,cold1,cold2,heat1,heat2,smallbody,largebody,hydrowings
    void Start()
    {
        setNonBaseCosmetics(false);
    }

    void Update()
    {
        // Behold one of the worst update functions ever written, i know its bad, but it works.
        // Feel free to come up with a better solution. However, it it aint broke, don't fix it.

        // Special cosmetics 
        // Case 1: Ovipositor
        if(specialTraits[4].status == TraitStatus.Purchased)//FlexAb
        {
            nonBaseCosmetics[4].SetActive(true);
            nonBaseCosmetics[2].SetActive(false);
        }
        else if(specialTraits[3].status == TraitStatus.Purchased)//LongOvi
        {
            nonBaseCosmetics[3].SetActive(true);
            nonBaseCosmetics[2].SetActive(false);
            nonBaseCosmetics[1].SetActive(false);
            nonBaseCosmetics[0].SetActive(false);
        }
        else if(specialTraits[2].status == TraitStatus.Purchased)//ShortOvi
        {
            nonBaseCosmetics[2].SetActive(true);
            nonBaseCosmetics[4].SetActive(false);
            nonBaseCosmetics[3].SetActive(false);
            nonBaseCosmetics[1].SetActive(false);
            nonBaseCosmetics[0].SetActive(false);
        }
        else if(specialTraits[1].status == TraitStatus.Purchased)//Ecto
        {
            nonBaseCosmetics[1].SetActive(true);
            nonBaseCosmetics[3].SetActive(false);
            nonBaseCosmetics[2].SetActive(false);
            nonBaseCosmetics[0].SetActive(false);
        }
        else if(specialTraits[0].status == TraitStatus.Purchased)//Endo
        {
            nonBaseCosmetics[0].SetActive(true);
            nonBaseCosmetics[3].SetActive(false);
            nonBaseCosmetics[2].SetActive(false);
            nonBaseCosmetics[1].SetActive(false);
        }
        else//No ovipositor purchased yet
        {
            nonBaseCosmetics[3].SetActive(false);
            nonBaseCosmetics[2].SetActive(false);
            nonBaseCosmetics[1].SetActive(false);
            nonBaseCosmetics[0].SetActive(false);
        }
        
        // Case 2: Venom position
        if(specialTraits[6].status == TraitStatus.Purchased) // If venom2
        {
            if(specialTraits[4].status == TraitStatus.Purchased)//FlexAb
            {
                nonBaseCosmetics[10].SetActive(true);
                nonBaseCosmetics[8].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
            }
            else if(specialTraits[2].status == TraitStatus.Purchased ||
               specialTraits[0].status == TraitStatus.Purchased)//Shortovi or ecto
            {
                nonBaseCosmetics[8].SetActive(true);
                nonBaseCosmetics[5].SetActive(false);
                nonBaseCosmetics[6].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
                nonBaseCosmetics[9].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
            else if(specialTraits[3].status == TraitStatus.Purchased ||
               specialTraits[1].status == TraitStatus.Purchased)//Longovi or endo
            {
                nonBaseCosmetics[9].SetActive(true);
                nonBaseCosmetics[5].SetActive(false);
                nonBaseCosmetics[6].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
                nonBaseCosmetics[8].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
            else //No ovipositor yet
            {
                nonBaseCosmetics[5].SetActive(false);
                nonBaseCosmetics[6].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
                nonBaseCosmetics[8].SetActive(false);
                nonBaseCosmetics[9].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
        }
        else if(specialTraits[5].status == TraitStatus.Purchased) // If venom1
        {
            if(specialTraits[4].status == TraitStatus.Purchased)//FlexAb
            {
                nonBaseCosmetics[7].SetActive(true);
                nonBaseCosmetics[5].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
            else if(specialTraits[2].status == TraitStatus.Purchased ||
               specialTraits[0].status == TraitStatus.Purchased)//Shortovi or ecto
            {
                nonBaseCosmetics[5].SetActive(true);
                nonBaseCosmetics[6].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
                nonBaseCosmetics[8].SetActive(false);
                nonBaseCosmetics[9].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
            else if(specialTraits[3].status == TraitStatus.Purchased ||
               specialTraits[1].status == TraitStatus.Purchased)//Longovi or endo
            {
                nonBaseCosmetics[6].SetActive(true);
                nonBaseCosmetics[5].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
                nonBaseCosmetics[8].SetActive(false);
                nonBaseCosmetics[9].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
            else //No ovipositor yet
            {
                nonBaseCosmetics[5].SetActive(false);
                nonBaseCosmetics[6].SetActive(false);
                nonBaseCosmetics[7].SetActive(false);
                nonBaseCosmetics[8].SetActive(false);
                nonBaseCosmetics[9].SetActive(false);
                nonBaseCosmetics[10].SetActive(false);
            }
        }
        else//No venom
        {
            nonBaseCosmetics[5].SetActive(false);
            nonBaseCosmetics[6].SetActive(false);
            nonBaseCosmetics[7].SetActive(false);
            nonBaseCosmetics[8].SetActive(false);
            nonBaseCosmetics[9].SetActive(false);
            nonBaseCosmetics[10].SetActive(false);
        }

        // Case 3: Hot/Cold Effect
        if(specialTraits[8].status == TraitStatus.Purchased) // If cold2
        {
            if(specialTraits[11].status == TraitStatus.Purchased)//Small body
            {
                nonBaseCosmetics[18].SetActive(true);
                nonBaseCosmetics[19].SetActive(false);
                nonBaseCosmetics[17].SetActive(false);
                nonBaseCosmetics[12].SetActive(false);
            }
            else if(specialTraits[12].status == TraitStatus.Purchased)//Large body
            {
                nonBaseCosmetics[19].SetActive(true);
                nonBaseCosmetics[18].SetActive(false);
                nonBaseCosmetics[17].SetActive(false);
                nonBaseCosmetics[13].SetActive(false);
            }
            else//Base body
            {
                nonBaseCosmetics[17].SetActive(true);
                nonBaseCosmetics[18].SetActive(false);
                nonBaseCosmetics[19].SetActive(false);
                nonBaseCosmetics[11].SetActive(false);
            }
        }
        else if(specialTraits[7].status == TraitStatus.Purchased) // If cold1
        {
            if(specialTraits[11].status == TraitStatus.Purchased)//Small body
            {
                nonBaseCosmetics[12].SetActive(true);
                nonBaseCosmetics[18].SetActive(false);
                nonBaseCosmetics[11].SetActive(false);
                nonBaseCosmetics[13].SetActive(false);
            }
            else if(specialTraits[12].status == TraitStatus.Purchased)//Large body
            {
                nonBaseCosmetics[13].SetActive(true);
                nonBaseCosmetics[19].SetActive(false);
                nonBaseCosmetics[11].SetActive(false);
                nonBaseCosmetics[12].SetActive(false);
            }
            else//Base body
            {
                nonBaseCosmetics[11].SetActive(true);
                nonBaseCosmetics[17].SetActive(false);
                nonBaseCosmetics[12].SetActive(false);
                nonBaseCosmetics[13].SetActive(false);
            }
        }
        else//No cold resistance
        {
            nonBaseCosmetics[11].SetActive(false);
            nonBaseCosmetics[12].SetActive(false);
            nonBaseCosmetics[13].SetActive(false);
        }

        if(specialTraits[10].status == TraitStatus.Purchased) // If heat2
        {
            if(specialTraits[11].status == TraitStatus.Purchased)//Small body
            {
                nonBaseCosmetics[21].SetActive(true);
                nonBaseCosmetics[22].SetActive(false);
                nonBaseCosmetics[20].SetActive(false);
                nonBaseCosmetics[15].SetActive(false);
            }
            else if(specialTraits[12].status == TraitStatus.Purchased)//Large body
            {
                nonBaseCosmetics[22].SetActive(true);
                nonBaseCosmetics[21].SetActive(false);
                nonBaseCosmetics[20].SetActive(false);
                nonBaseCosmetics[16].SetActive(false);
            }
            else//Base body
            {
                nonBaseCosmetics[20].SetActive(true);
                nonBaseCosmetics[21].SetActive(false);
                nonBaseCosmetics[22].SetActive(false);
                nonBaseCosmetics[14].SetActive(false);
            }
        }
        else if(specialTraits[9].status == TraitStatus.Purchased) // If heat1
        {
            if(specialTraits[11].status == TraitStatus.Purchased)//Small body
            {
                nonBaseCosmetics[15].SetActive(true);
                nonBaseCosmetics[14].SetActive(false);
                nonBaseCosmetics[16].SetActive(false);
                nonBaseCosmetics[21].SetActive(false);
            }
            else if(specialTraits[12].status == TraitStatus.Purchased)//Large body
            {
                nonBaseCosmetics[16].SetActive(true);
                nonBaseCosmetics[14].SetActive(false);
                nonBaseCosmetics[15].SetActive(false);
                nonBaseCosmetics[22].SetActive(false);
            }
            else//Base body
            {
                nonBaseCosmetics[14].SetActive(true);
                nonBaseCosmetics[15].SetActive(false);
                nonBaseCosmetics[16].SetActive(false);
                nonBaseCosmetics[20].SetActive(false);
            }
        }
        else//No heat resistance
        {
            nonBaseCosmetics[14].SetActive(false);
            nonBaseCosmetics[15].SetActive(false);
            nonBaseCosmetics[16].SetActive(false);
        }

        // Case 4: Wing size based on body size
// NOTE: start of nonBaseCosmetics[] = sosa,losa,stosa,ltosa,stola,yso,ylo,yla,rso,rlo,rla,bb,bs,bl,rb,rs,rl,bbb,bsb,blb,rbb,rsb,rlb,
// hw,bws(24),hws,bwl,hwl
// NOTE: specialTraits[] = Ecto,Endo,ShortOvi,LongOvi,FlexAb,Venom1,Venom2,cold1,cold2,heat1,heat2,smallbody(11),largebody,hydrowings
        if(specialTraits[11].status == TraitStatus.Purchased) // If small body
        {
            if(specialTraits[13].status == TraitStatus.Purchased)//Hydro wings
            {
                nonBaseCosmetics[25].SetActive(true);
                nonBaseCosmetics[23].SetActive(false);
                nonBaseCosmetics[24].SetActive(false);
            }
            else//Normal wings
            {
                nonBaseCosmetics[24].SetActive(true);
                nonBaseCosmetics[25].SetActive(false);
                baseCosmetics[3].SetActive(false);
            }
        }
        else if(specialTraits[12].status == TraitStatus.Purchased) // If large body
        {
            if(specialTraits[13].status == TraitStatus.Purchased)//Hydro wings
            {
                nonBaseCosmetics[27].SetActive(true);
                nonBaseCosmetics[26].SetActive(false);
                nonBaseCosmetics[23].SetActive(false);
            }
            else//Normal wings
            {
                nonBaseCosmetics[26].SetActive(true);
                nonBaseCosmetics[27].SetActive(false);
                baseCosmetics[3].SetActive(false);
            }
        }
        else//Standard body, standard wing position
        {
            if(specialTraits[13].status == TraitStatus.Purchased)//Hydro wings
            {
                nonBaseCosmetics[23].SetActive(true);
                nonBaseCosmetics[25].SetActive(false);
                nonBaseCosmetics[27].SetActive(false);
                baseCosmetics[3].SetActive(false);
            }
            else//Normal wings
            {
                nonBaseCosmetics[23].SetActive(false);
                nonBaseCosmetics[24].SetActive(false);
                nonBaseCosmetics[26].SetActive(false);
                baseCosmetics[3].SetActive(true);
            }
        }
    }

    public void setBaseCosmetics(bool b)
    {
        foreach (GameObject bodyPart in baseCosmetics)
        {
            bodyPart.SetActive(b);
        }
    }
    public void setNonBaseCosmetics(bool b)
    {
        foreach (GameObject bodyPart in nonBaseCosmetics)
        {
            bodyPart.SetActive(b);
        }
    }
}