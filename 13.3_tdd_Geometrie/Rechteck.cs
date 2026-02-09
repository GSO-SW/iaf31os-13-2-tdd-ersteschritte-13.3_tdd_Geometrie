using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13._3_tdd_Geometrie
{
    // Klasse muss public sein, sonst kann sie das 
    // externe Testprojekt nicht nutzen.
    public class Rechteck 
    {
        private int breite;
        private int hoehe;
		
		public Rechteck(){
			
		}
		
		public Rechteck(int breite, int hoehe){
			this.breite = breite;
			this.hoehe = hoehe;
		}

        public int Breite { 
            get { return breite; } 
            set 
			{ 
				if(breite < 0){
					throw new ArgumentOutOfRangeException();
				}
				else{
				
					breite = value; 
				}
			
			}
            
        }
        public int Hoehe { 
            get { return hoehe; } 
            set 
			{ 
				if(hoehe < 0){
					throw new ArgumentOutOfRangeException();
				}
				else{
				
					hoehe = value; 
				}
			
			}
        }

        public void Skalieren(double faktor)
        {
            if (faktor <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            breite = Convert.ToInt32(breite * faktor);
            hoehe = Convert.ToInt32(hoehe * faktor);
        }
		
		public void Umfang(){
			return hoehe * 2 + breite * 2;
		}
		
		public void Flaeche(){
			return hoehe * breite;
		}
    }
}
