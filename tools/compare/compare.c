#include "determinism.h"

#include "physics_world.h"
#include "body.h"
#include "contact.h"
#include "shape.h"
#include "recording.h"
#include "box3d/box3d.h"
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
int main(int c,char**v){ if(c>4){/*bench*/ for(int k=0;k<8;++k){ b3WorldDef d=b3DefaultWorldDef(); d.workerCount=atoi(v[4]); b3WorldId w=b3CreateWorld(&d); if(v[1][0]=='h') CreateFallingHinges(w); else if(v[1][0]=='r') CreateFallingRagdolls(w); else CreateWavePile(w); uint64_t t=b3GetTicks(); for(int i=0;i<atoi(v[2]);++i) b3World_Step(w,1.0f/60.0f,4); printf("%.1f ",b3GetMilliseconds(t)); b3DestroyWorld(w);} printf("\n"); return 0;} int steps=atoi(v[2]), dump=c>3?atoi(v[3]):-1;
 b3WorldDef d=b3DefaultWorldDef(); d.workerCount=1; b3WorldId w=b3CreateWorld(&d);
 if(v[1][0]=='h') CreateFallingHinges(w); else if(v[1][0]=='r') CreateFallingRagdolls(w); else CreateWavePile(w);
 for(int i=0;i<steps;++i){ b3World_Step(w,1.0f/60.0f,4); b3World*x=b3GetWorldFromId(w);
  printf("%d %016llx\n",i,(unsigned long long)b3HashWorldState(x));
  if(i==dump){ for(int b=0;b<x->bodies.count;++b){ b3Body*q=x->bodies.data+b; if(q->id!=b)continue; b3BodySim*s=b3GetBodySim(x,q); b3BodyState*t=b3GetBodyState(x,q); unsigned u[13]={0}; memcpy(u,&s->transform.p,12); memcpy(u+3,&s->transform.q,16); if(t){memcpy(u+7,&t->linearVelocity,12);memcpy(u+10,&t->angularVelocity,12);} printf("b%d",b); for(int k=0;k<13;++k)printf(" %08x",u[k]); printf("\n"); } for(int k=0;k<x->contacts.count;++k){ b3Contact*q=x->contacts.data+k; if(q->contactId!=k)continue; for(int m=0;m<q->manifoldCount;++m){ b3Manifold*f=q->manifolds+m; unsigned u[3]; memcpy(u,&f->normal,12); printf("c%d bodies %d %d t %d %d ch %d m%d n %08x %08x %08x :",k,q->edges[0].bodyId,q->edges[1].bodyId,x->shapes.data[q->shapeIdA].type,x->shapes.data[q->shapeIdB].type,q->childIndex,m,u[0],u[1],u[2]); for(int p=0;p<f->pointCount;++p){ memcpy(u,&f->points[p].separation,4); memcpy(u+1,&f->points[p].normalImpulse,4); printf(" [%x %08x %08x]",f->points[p].featureId,u[0],u[1]);} memcpy(u,&f->rollingImpulse,12); printf(" r %08x %08x %08x",u[0],u[1],u[2]); memcpy(u,&f->points[0].baseSeparation,4); memcpy(u+1,&q->cachedRotationB,8); printf(" fl %x base %08x rot %08x %08x",q->flags,u[0],u[1],u[2]); memcpy(u,&f->points[0].anchorB,12); printf(" aB %08x %08x %08x\n",u[0],u[1],u[2]);}} return 0;}
 } return 0;}
