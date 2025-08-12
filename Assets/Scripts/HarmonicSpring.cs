//this is modified code from https://www.ryanjuckett.com/damped-springs/
//original code and license included in 'spring.cs'

using UnityEngine;

public class HarmonicSpring
{
    public static void CalcDampedSimpleHarmonicMotion
    (
        ref float position,         // 'live' position value
        ref float velocity,         // 'live' velocity value
        float equilibriumPosition,  // goal / rest position
        float deltaTime,            // time to update over
        float angularFrequency,     // angular frequency of motion
        float dampingRatio          // damping ratio of motion
    )
    {
        const float epsilon = 0.0001f;

        float m_posPosCoef;
        float m_posVelCoef;
        float m_velPosCoef;
        float m_velVelCoef;

        // force values into legal range
        if (dampingRatio < 0.0f) dampingRatio = 0.0f;
        if (angularFrequency < 0.0f) angularFrequency = 0.0f;

        // if there is no angular frequency, the spring will not move and we can
        // return identity
        if (angularFrequency < epsilon)
        {
            return;
        }

        if (dampingRatio > 1.0f + epsilon)
        {
            // over-damped
            float za = -angularFrequency * dampingRatio;
            float zb = angularFrequency * Mathf.Sqrt(dampingRatio * dampingRatio - 1.0f);
            float z1 = za - zb;
            float z2 = za + zb;


            float e1 = Mathf.Exp(z1 * deltaTime);
            float e2 = Mathf.Exp(z2 * deltaTime);

            float invTwoZb = 1.0f / (2.0f * zb); // = 1 / (z2 - z1)

            float e1_Over_TwoZb = e1 * invTwoZb;
            float e2_Over_TwoZb = e2 * invTwoZb;

            float z1e1_Over_TwoZb = z1 * e1_Over_TwoZb;
            float z2e2_Over_TwoZb = z2 * e2_Over_TwoZb;

            m_posPosCoef = e1_Over_TwoZb * z2 - z2e2_Over_TwoZb + e2;
            m_posVelCoef = -e1_Over_TwoZb + e2_Over_TwoZb;

            m_velPosCoef = (z1e1_Over_TwoZb - z2e2_Over_TwoZb + e2) * z2;
            m_velVelCoef = -z1e1_Over_TwoZb + z2e2_Over_TwoZb;
        }
        else if (dampingRatio < 1.0f - epsilon)
        {
            // under-damped
            float omegaZeta = angularFrequency * dampingRatio;
            float alpha = angularFrequency * Mathf.Sqrt(1.0f - dampingRatio * dampingRatio);

            float expTerm = Mathf.Exp(-omegaZeta * deltaTime);
            float cosTerm = Mathf.Cos(alpha * deltaTime);
            float sinTerm = Mathf.Sin(alpha * deltaTime);

            float invAlpha = 1.0f / alpha;

            float expSin = expTerm * sinTerm;
            float expCos = expTerm * cosTerm;
            float expOmegaZetaSin_Over_Alpha = expTerm * omegaZeta * sinTerm * invAlpha;

            m_posPosCoef = expCos + expOmegaZetaSin_Over_Alpha;
            m_posVelCoef = expSin * invAlpha;

            m_velPosCoef = -expSin * alpha - omegaZeta * expOmegaZetaSin_Over_Alpha;
            m_velVelCoef = expCos - expOmegaZetaSin_Over_Alpha;
        }
        else
        {
            // critically damped
            float expTerm = Mathf.Exp(-angularFrequency * deltaTime);
            float timeExp = deltaTime * expTerm;
            float timeExpFreq = timeExp * angularFrequency;

            m_posPosCoef = timeExpFreq + expTerm;
            m_posVelCoef = timeExp;

            m_velPosCoef = -angularFrequency * timeExpFreq;
            m_velVelCoef = -timeExpFreq + expTerm;
        }

        float oldPos = position - equilibriumPosition;
        position = (oldPos * m_posPosCoef) + (velocity * m_posVelCoef) + equilibriumPosition;
        velocity = (oldPos * m_velPosCoef) + (velocity * m_velVelCoef);
    }

}


